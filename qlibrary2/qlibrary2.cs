using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;
using intra_library;

namespace qlibrary2
{
    public class qfunciones2
    {
        public String error, url, marc, agen, nom, ape, quebitacora;
        public int ident;

        public bool login_me(String login, String pass, String fecha, String hora)
        {
            funciones obj = new funciones();
            if (obj.conexion("cons", "select id,url,marc,agen,nombres,apellidos from Tquestlogin where login='" + login + "' AND pass='" + pass + "'"))
            {
                if (obj.dt.Rows.Count < 1 || obj.dt.Rows.Count > 1)
                {
                    error = "login o password incorrecto";
                    obj.dt.Dispose();
                    obj.dt = null;
                    obj = null;
                    return false;
                }
                else
                {
                    ident = int.Parse(obj.dt.Rows[0][0].ToString());
                    url = obj.dt.Rows[0][1].ToString();
                    marc = obj.dt.Rows[0][2].ToString();
                    agen = obj.dt.Rows[0][3].ToString();
                    nom = obj.dt.Rows[0][4].ToString();
                    ape = obj.dt.Rows[0][5].ToString();
                    obj.dt.Dispose();

                    if (url == "reportegolfo.aspx") quebitacora = "Tbitacora3";
                    else quebitacora = "Tbitacora";


                    if ((ident != 1) && (ident != 52))
                    {
                        if (obj.conexion("mod", "insert into " + quebitacora + " values (" + ident + ",'" + nom + "','" + ape + "','" + marc + "','" + agen + "','" + url + "','" + fecha + "','" + hora + "')"))
                        {
                            obj.dt = null;
                            obj = null;
                            return true;
                        }
                        else
                        {
                            error = obj.error;
                            obj.error = null;
                            obj = null;
                            return false;
                        }
                    }
                    else
                    {
                        obj.dt.Dispose();
                        obj.dt = null;
                        obj = null;
                        return true;
                    }
                }
            }
            else
            {
                error = obj.error;
                obj.error = null;
                obj = null;
                return false;
            }
        }






    }
}