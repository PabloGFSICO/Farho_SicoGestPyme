using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Windows.Forms;
using Opc.Ua;
using Opc.Ua.Client;
using Siemens.UAClientHelper;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {

        #region Fields
        private Session mySession;
        private Subscription mySubscription;
        private UAClientHelperAPI myClientHelperAPI;
        private EndpointDescription mySelectedEndpoint;
        private MonitoredItem myMonitoredItem;
        private List<String> myRegisteredNodeIdStrings;
        private ReferenceDescriptionCollection myReferenceDescriptionCollection;
        private List<string[]> myStructList;
        //private UAClientCertForm myCertForm; //PABLO: NO LO NECESITAMOS (FORMULARIO DE CERTIFICADO)
        private Int16 itemCount;
        #endregion





        public Form1()
        {
            InitializeComponent();

            myClientHelperAPI = new UAClientHelperAPI();
            myRegisteredNodeIdStrings = new List<String>();
            browsePage.Enabled = false;
            rwPage.Enabled = false;
            subscribePage.Enabled = false;
            structPage.Enabled = false;
            methodPage.Enabled = false;
            itemCount = 0;

            ListarEndPoint();
        }




        private void EndpointButton_Click(object sender, EventArgs e)
        {
            ListarEndPoint();
            //bool foundEndpoints = false;
            //endpointListView.Items.Clear();
            ////The local discovery URL for the discovery server
            //string discoveryUrl = discoveryTextBox.Text;
            //try
            //{

            //    ApplicationDescriptionCollection servers = myClientHelperAPI.FindServers(discoveryUrl);
            //    foreach (ApplicationDescription ad in servers)
            //    {
            //        foreach (string url in ad.DiscoveryUrls)
            //        {

            //            try
            //            {
            //                EndpointDescriptionCollection endpoints = myClientHelperAPI.GetEndpoints(url);
            //                foundEndpoints = foundEndpoints || endpoints.Count > 0;
            //                foreach (EndpointDescription ep in endpoints)
            //                {
            //                    string securityPolicy = ep.SecurityPolicyUri.Remove(0, 42);
            //                    string key = "[" + ad.ApplicationName + "] " + " [" + ep.SecurityMode + "] " + " [" + securityPolicy + "] " + " [" + ep.EndpointUrl + "]";
            //                    if (!endpointListView.Items.ContainsKey(key))
            //                    {
            //                        endpointListView.Items.Add(key, key, 0).Tag = ep;
            //                    }

            //                }
            //            }
            //            catch (ServiceResultException sre)
            //            {
            //                //If an url in ad.DiscoveryUrls can not be reached, myClientHelperAPI will throw an Exception
            //                MessageBox.Show(sre.Message, "Error");
            //            }

            //        }
            //        if (!foundEndpoints)
            //        {
            //            MessageBox.Show("Could not get any Endpoints", "Error");
            //        }
            //    }
            //}
            //catch (Exception ex)
            //{                
            //    MessageBox.Show(  ex.ToString()  , "Error");
            //}
        }




        //private void EndpointListView_ItemSelectionChanged(object sender, ListViewItemSelectionChangedEventArgs e)
        //{
        //    mySelectedEndpoint = (EndpointDescription)e.Item.Tag;
        //}



        //CONECTAR CON ENDPOINT
        private void epConnectServerButton_Click(object sender, EventArgs e)
        {
            ConectarEndPoint(mySelectedEndpoint );

            ////Check if sessions exists; If yes > delete subscriptions and disconnect
            //if (mySession != null && !mySession.Disposed)
            //{
            //    try
            //    {
            //        mySubscription.Delete(true);
            //    }
            //    catch
            //    {
            //        ;
            //    }

            //    myClientHelperAPI.Disconnect();
            //    mySession = myClientHelperAPI.Session;

            //    ResetUI();
            //}
            //else
            //{
            //    try
            //    {
            //        //Register mandatory events (cert and keep alive)
            //        myClientHelperAPI.KeepAliveNotification += new KeepAliveEventHandler(Notification_KeepAlive);
            //        myClientHelperAPI.CertificateValidationNotification += new CertificateValidationEventHandler(Notification_ServerCertificate);

            //        //Check for a selected endpoint
            //        if (mySelectedEndpoint != null)
            //        {
            //            //Call connect
            //            myClientHelperAPI.Connect(mySelectedEndpoint, userPwButton.Checked, userTextBox.Text, pwTextBox.Text).Wait();
            //            //Extract the session object for further direct session interactions
            //            mySession = myClientHelperAPI.Session;

            //            //UI settings
            //            epConnectServerButton.Text = "Disconnect from server";
            //            browsePage.Enabled = true;
            //            rwPage.Enabled = true;
            //            subscribePage.Enabled = true;
            //            structPage.Enabled = true;
            //            methodPage.Enabled = true;
            //            //myCertForm = null;  //PABLO: NO LO NECESITAMOS (FORMULARIO DE CERTIFICADO)
            //        }
            //        else
            //        {
            //            MessageBox.Show("Please select an endpoint before connecting", "Error");
            //            return;
            //        }
            //    }
            //    catch (Exception ex)
            //    {
            //        //myCertForm = null;    //PABLO: NO LO NECESITAMOS (FORMULARIO DE CERTIFICADO)
            //        ResetUI();
            //        MessageBox.Show(ex.InnerException.Message, "Error");
            //    }
            //}
        }



        private void ResetUI()
        {
            descriptionGridView.Rows.Clear();
            nodeTreeView.Nodes.Clear();
            myReferenceDescriptionCollection = null;
            structGridView.Rows.Clear();
            inputArgumentsGridView.Rows.Clear();
            outputArgumentsGridView.Rows.Clear();
            myStructList = null;

            subscriptionTextBox.Text = "";
            subscriptionIdTextBox.Text = "";
            readIdTextBox.Text = "";
            writeIdTextBox.Text = "";
            readTextBox.Text = "";
            writeTextBox.Text = "";
            rgReadTextBox.Text = "";
            rgWriteTextBox.Text = "";
            rgNodeIdTextBox.Text = "";
            regNodeIdTextBox.Text = "";
            epConnectServerButton.Text = "Connect to server";

            browsePage.Enabled = false;
            rwPage.Enabled = false;
            subscribePage.Enabled = false;
            structPage.Enabled = false;
            methodPage.Enabled = false;

            opcTabControl.SelectedIndex = 0;
        }






        //EVENTOS OPC -------------------------------------------------------------------------------------------
        #region "OpcEventHandlers"

        private void Notification_ServerCertificate(CertificateValidator cert, CertificateValidationEventArgs e)
        {
            //Handle certificate here
            //To accept a certificate manually move it to the root folder (Start > mmc.exe > add snap-in > certificates)
            //Or handle via UAClientCertForm

            if (this.InvokeRequired)
            {
                this.BeginInvoke(new CertificateValidationEventHandler(Notification_ServerCertificate), cert, e);
                return;
            }

            try
            {
                //Search for the server's certificate in store; if found -> accept
                X509Store store = new X509Store(StoreName.Root, StoreLocation.CurrentUser);
                store.Open(OpenFlags.ReadOnly);
                X509CertificateCollection certCol = store.Certificates.Find(X509FindType.FindByThumbprint, e.Certificate.Thumbprint, true);
                store.Close();
                if (certCol.Capacity > 0)
                {
                    e.Accept = true;
                }

                //Show cert dialog if cert hasn't been accepted yet
                else
                {
                    MessageBox.Show("Se requiere certificado." + Environment.NewLine + "Esta versión no admite conexiones con certificados." , "Certificado");

                    //---- DESCOMENTAR LAS SIGUIENTES LINEAS PARA UTILIZAR CERTIFICADOS ---------------

                    //if (!e.Accept & myCertForm == null)
                    //{
                    //    myCertForm = new UAClientCertForm(e);
                    //    myCertForm.ShowDialog();
                    //}
                    //---------------------------------------------------------------------------------
                }
            }
            catch
            {
                ;
            }
        }


        private void Notification_KeepAlive(Session sender, KeepAliveEventArgs e)
        {
            if (this.InvokeRequired)
            {
                this.BeginInvoke(new KeepAliveEventHandler(Notification_KeepAlive), sender, e);
                return;
            }

            try
            {
                // check for events from discarded sessions.
                if (!Object.ReferenceEquals(sender, mySession))
                {
                    return;
                }

                // check for disconnected session.
                if (!ServiceResult.IsGood(e.Status))
                {
                    // try reconnecting using the existing session state
                    mySession.Reconnect();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error");
                ResetUI();
            }
        }


        #endregion

        private void endpointListView_ItemSelectionChanged(object sender, ListViewItemSelectionChangedEventArgs e)
        {
            mySelectedEndpoint = (EndpointDescription)e.Item.Tag;
        }

        private void readValButton_Click(object sender, EventArgs e)
        {
            List<String> nodeIdStrings = new List<String>();
            List<String> values = new List<String>();
            nodeIdStrings.Add(readIdTextBox.Text);
            try
            {
                values = myClientHelperAPI.ReadValues(nodeIdStrings);
                readTextBox.Text = values.ElementAt<String>(0);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error");
            }

        }

        private void writeValButton_Click(object sender, EventArgs e)
        {
            List<String> values = new List<string>();
            List<String> nodeIdStrings = new List<string>();
            values.Add(writeTextBox.Text);
            nodeIdStrings.Add(writeIdTextBox.Text);
            try
            {
                myClientHelperAPI.WriteValues(values, nodeIdStrings);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error");
            }

        }




        private void ListarEndPoint()
        {
            bool foundEndpoints = false;
            endpointListView.Items.Clear();
            //The local discovery URL for the discovery server
            string discoveryUrl = discoveryTextBox.Text;
            try
            {

                ApplicationDescriptionCollection servers = myClientHelperAPI.FindServers(discoveryUrl);
                foreach (ApplicationDescription ad in servers)
                {
                    foreach (string url in ad.DiscoveryUrls)
                    {

                        try
                        {
                            EndpointDescriptionCollection endpoints = myClientHelperAPI.GetEndpoints(url);
                            foundEndpoints = foundEndpoints || endpoints.Count > 0;
                            foreach (EndpointDescription ep in endpoints)
                            {
                                string securityPolicy = ep.SecurityPolicyUri.Remove(0, 42);
                                string key = "[" + ad.ApplicationName + "] " + " [" + ep.SecurityMode + "] " + " [" + securityPolicy + "] " + " [" + ep.EndpointUrl + "]";
                                if (!endpointListView.Items.ContainsKey(key))
                                {
                                    endpointListView.Items.Add(key, key, 0).Tag = ep;
                                    string vServerTC = "[Siemens OPC UA Server for WinCC Panel RT]  [None]  [#None]  [opc.tcp://desktop-63tu4n6:4870/]" ;

                                    if (key ==vServerTC )
                                    {
                                        ConectarEndPoint(ep);
                                    }

                                }

                            }
                        }
                        catch (ServiceResultException sre)
                        {
                            //If an url in ad.DiscoveryUrls can not be reached, myClientHelperAPI will throw an Exception
                            MessageBox.Show(sre.Message, "Error");
                        }

                    }
                    if (!foundEndpoints)
                    {
                        MessageBox.Show("Could not get any Endpoints", "Error");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), "Error");
            }

        }


        private void ConectarEndPoint(EndpointDescription pEndPoint)
        {
            //Check if sessions exists; If yes > delete subscriptions and disconnect
            if (mySession != null && !mySession.Disposed)
            {
                try
                {
                    mySubscription.Delete(true);
                }
                catch
                {
                    ;
                }

                myClientHelperAPI.Disconnect();
                mySession = myClientHelperAPI.Session;

                ResetUI();
            }
            else
            {
                try
                {
                    //Register mandatory events (cert and keep alive)
                    myClientHelperAPI.KeepAliveNotification += new KeepAliveEventHandler(Notification_KeepAlive);
                    myClientHelperAPI.CertificateValidationNotification += new CertificateValidationEventHandler(Notification_ServerCertificate);

                    //Check for a selected endpoint
                    if (pEndPoint  != null)
                    {
                        //Call connect
                        myClientHelperAPI.Connect(pEndPoint , userPwButton.Checked, userTextBox.Text, pwTextBox.Text).Wait();
                        //Extract the session object for further direct session interactions
                        mySession = myClientHelperAPI.Session;

                        //UI settings
                        epConnectServerButton.Text = "Disconnect from server";
                        browsePage.Enabled = true;
                        rwPage.Enabled = true;
                        subscribePage.Enabled = true;
                        structPage.Enabled = true;
                        methodPage.Enabled = true;
                        //myCertForm = null;  //PABLO: NO LO NECESITAMOS (FORMULARIO DE CERTIFICADO)
                    }
                    else
                    {
                        MessageBox.Show("Please select an endpoint before connecting", "Error");
                        return;
                    }
                }
                catch (Exception ex)
                {
                    //myCertForm = null;    //PABLO: NO LO NECESITAMOS (FORMULARIO DE CERTIFICADO)
                    ResetUI();
                    MessageBox.Show(ex.InnerException.Message, "Error");
                }
            }

        }
    }
}
