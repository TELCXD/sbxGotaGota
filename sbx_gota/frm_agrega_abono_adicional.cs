using sbx_gota.MODEL;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace sbx_gota
{
    public partial class frm_agrega_abono_adicional : Form
    {
        //Delegado
        public delegate void EnviarInfo(string dato);
        public event EnviarInfo Enviainfo;

        public int id_cuentacobro { get; set; }
        public string ValorCuota { get; set; }

        public string ValorSaldo { get; set; }

        int v_validado = 0;
        bool v_ok = true;

        public frm_agrega_abono_adicional()
        {
            InitializeComponent();
        }

        private void frm_agrega_abono_adicional_Load(object sender, EventArgs e)
        {
            txt_id_cuenta_cobro.Text = id_cuentacobro.ToString();
        }

        private void txt_valor_abono_TextChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txt_valor_abono.Text))
            {
                if (!double.TryParse(txt_valor_abono.Text, out double numero))
                {
                    MessageBox.Show("Por favor, ingrese un número válido.");
                    txt_valor_abono.Clear();
                }
            }
        }

        private void txt_valor_abono_KeyUp(object sender, KeyEventArgs e)
        {
            double vlr = 0;
            string vF = "";
            if (txt_valor_abono.Text != "")
            {
                vlr = Convert.ToDouble(txt_valor_abono.Text);
                vF = vlr.ToString("N0");
                txt_valor_abono.Text = vF;
                txt_valor_abono.SelectionStart = txt_valor_abono.Text.Length;
            }
        }

        private void btn_guardar_Click(object sender, EventArgs e)
        {
            v_validado = 0;
            DataTable dt_maxima_cuota = new DataTable();
            DataTable dt_id_max_plan_pagos = new DataTable();

            errorProvider1.Clear();
            if (txt_valor_abono.Text.Trim() == "")
            {
                errorProvider1.SetError(txt_valor_abono, "Ingrese Abono");
                v_validado++;
            }

            if (v_validado == 0)
            {
                if (Convert.ToDouble(txt_valor_abono.Text) <= 0)
                {
                    MessageBox.Show("Abono NO puede ser menor o igual a cero");
                    v_validado++;
                }

                if (v_validado == 0)
                {
                    if (Convert.ToDouble(txt_valor_abono.Text) > Convert.ToDouble(ValorSaldo))
                    {
                        MessageBox.Show("Abono NO puede ser mayor al valor de saldo: " + ValorSaldo);
                        v_validado++;
                    }

                    if (v_validado == 0)
                    {
                        //Eliminar cuotas en estado pendiente
                        cls_plan_pagos cls_Plan_Pagos = new cls_plan_pagos();
                        cls_Plan_Pagos.Id_cuentaCobro = Convert.ToInt32(txt_id_cuenta_cobro.Text);
                        v_ok = cls_Plan_Pagos.mtd_eliminar_cuotas_pendientes();

                        if (v_ok) 
                        {
                            //consulta ultima cuota
                            cls_Plan_Pagos.Id_cuentaCobro = Convert.ToInt32(txt_id_cuenta_cobro.Text);
                            dt_maxima_cuota = cls_Plan_Pagos.mtd_consultar_max_cuota();

                            int Cuota = 0;
                            DateTime FechaCuota = new DateTime();

                            foreach (DataRow item in dt_maxima_cuota.Rows)
                            {
                                Cuota = Convert.ToInt32(item["CuotaMaxima"]);
                                FechaCuota = Convert.ToDateTime(item["FechaCuota"]);
                            }

                            //crear cuota
                            cls_Plan_Pagos.Id_cuentaCobro = Convert.ToInt32(txt_id_cuenta_cobro.Text);
                            cls_Plan_Pagos.NumeroCuota = Cuota+1;
                            cls_Plan_Pagos.VlrCuota = txt_valor_abono.Text;
                            cls_Plan_Pagos.FechaCuota = FechaCuota.ToString();
                            cls_Plan_Pagos.Estado = "Pago adicional";
                            cls_Plan_Pagos.FechaRegistro = DateTime.Now.ToString();
                            v_ok = cls_Plan_Pagos.mtd_registrar();

                            if (v_ok) 
                            {
                                //consulta maximo id de plan de pagos
                                dt_id_max_plan_pagos = cls_Plan_Pagos.mtd_consultar_max_id_plan_pagos(Convert.ToInt32(txt_id_cuenta_cobro.Text));

                                int IdPlanPagos = 0;
                              
                                foreach (DataRow item in dt_id_max_plan_pagos.Rows)
                                {
                                    IdPlanPagos = Convert.ToInt32(item["MaxId"]);
                                }

                                cls_abonos cls_Abonos = new cls_abonos();
                                cls_Abonos.Id_plan_pagos = IdPlanPagos;
                                cls_Abonos.ValorAbono = txt_valor_abono.Text;
                                cls_Abonos.Nota = txt_nota.Text;
                                cls_Abonos.FechaRegistro = DateTime.Now.ToString();
                                v_ok = cls_Abonos.mtd_registrar();

                                if (v_ok)
                                {
                                    MessageBox.Show("Abono adicional registrado correctamente");
                                    Enviainfo(IdPlanPagos.ToString());
                                    this.Dispose();
                                }
                            }
                        }
                    }
                }
            }
        }
    }
}
