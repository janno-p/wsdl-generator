using System;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace WsdlGenerator.Excel
{
    public static class ComUtil
    {
        public static void Release<T>(T comObject) where T : class
        {
            if (comObject == null)
                return;

            try
            {
                Marshal.ReleaseComObject(comObject);
            }
            catch (Exception e)
            {
                MessageBox.Show(string.Format(@"Unable to release the COM Object : {0}", e));
            }
            finally
            {
                GC.Collect();
            }
        }

        public static void ReleaseOnly<T>(ref T @object) where T : class
        {
            if (@object != null)
                Marshal.ReleaseComObject(@object);
            @object = null;
        }
    }
}