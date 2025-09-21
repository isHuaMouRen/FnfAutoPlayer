using ToolLib.PosSelectorLib;
using ToolLib.CmdLib;
using ToolLib.HashLib;
using ToolLib.HexLib;
using ToolLib.HotkeyManagerLib;
using ToolLib.IniLib;
using ToolLib.InputLib;
using ToolLib.JsonLib;
using ToolLib.LogLib;
using ToolLib.MemoryLib;
using ToolLib.RegistryLib;

using System.Windows.Forms;
using System.IO;
using FnfAutoPlayer.Class;
using System;
using System.Threading.Tasks;
using System.Diagnostics;

namespace FnfAutoPlayer
{
    public partial class Main_Form : Form
    {
        #region Obj
        HotkeyManager hotkeyManager = new HotkeyManager();
        #endregion

        #region Var
        public static string RunPath = Directory.GetCurrentDirectory();
        public static string ConfigPath = $"{RunPath}\\config.json";
        public static string ChartFile;

        public static JsonConfig.OfficialChart.Root GlobalChart;

        public static bool isReady = false;
        public JsonConfig.OfficialChart.NoteInfo[] noteList;
        #endregion
        public Main_Form()
        {
            InitializeComponent();

            hotkeyManager.RegisterHotkey(HotkeyManager.Modifiers.None, Keys.Space, () => HotkeyPress());
        }

        private void button_ChartFileBroswer_Click(object sender, System.EventArgs e)
        {
            try
            {
                var dialog = new OpenFileDialog();
                dialog.Title = $"选择一个谱面";
                dialog.Filter = $"谱面文件|*.json";

                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    if (File.Exists(dialog.FileName))
                    {
                        ChartFile = dialog.FileName;
                        textBox_ChartFile.Text = ChartFile;

                        GlobalChart = Json.ReadJson<JsonConfig.OfficialChart.Root>(ChartFile);

                        string chartNumInfo = "音符数:  ";
                        if (GlobalChart.notes.easy != null)
                        {
                            chartNumInfo = $"{chartNumInfo}Easy-{GlobalChart.notes.easy.Length}  ";
                            radioButton_Easy.Enabled = true;
                        }
                        if (GlobalChart.notes.normal != null)
                        {
                            chartNumInfo = $"{chartNumInfo}Normal-{GlobalChart.notes.normal.Length}  ";
                            radioButton_Normal.Enabled = true;
                        }
                        if (GlobalChart.notes.hard != null)
                        {
                            chartNumInfo = $"{chartNumInfo}Hard-{GlobalChart.notes.hard.Length}  ";
                            radioButton_Hard.Enabled = true;
                        }
                        if (GlobalChart.notes.erect != null)
                        {
                            chartNumInfo = $"{chartNumInfo}Erect-{GlobalChart.notes.erect.Length}  ";
                            radioButton_Erect.Enabled = true;
                        }
                        if (GlobalChart.notes.nightmare != null)
                        {
                            chartNumInfo = $"{chartNumInfo}Nightmare-{GlobalChart.notes.nightmare.Length}  ";
                            radioButton_Nightmare.Enabled = true;
                        }
                        label_ChartFileInfo.Text = chartNumInfo;

                        if (GlobalChart.notes.easy != null || GlobalChart.notes.normal != null || GlobalChart.notes.hard != null)
                        {
                            panel_ezNormHd.Visible = true;
                            panel_EreNig.Visible = false;
                        }
                        else if (GlobalChart.notes.erect != null || GlobalChart.notes.nightmare != null)
                        {
                            panel_EreNig.Visible = true;
                            panel_ezNormHd.Visible = false;
                        }

                        groupBox_main.Enabled = true;

                    }
                    else
                    {
                        throw new FileNotFoundException("文件不存在");
                    }
                }
            }
            catch (System.Exception ex)
            {
                groupBox_main.Enabled = false;
                MessageBox.Show($"=====Error report=====\n\n{ex}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            
        }

        private void RadioSelected(object sender, EventArgs e)
        {
            button_Start.Enabled = true;
        }

        private void button_Start_Click(object sender, EventArgs e)
        {
            groupBox_main.Enabled = false;

            label_Tip.Enabled = true;
            label_Tip.Visible = true;
            button_Stop.Visible = true;
            button_Stop.Enabled = true;

            button_ChartFileBroswer.Enabled = false;

            isReady = true;
            /*if(MessageBox.Show($"是否选择谱面 {Path.GetFileName(ChartFile)} ?", "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Question)==DialogResult.Yes)
            {
                
            }
            else
            {
                groupBox_main.Enabled = true;
            }*/
        }

        private void HotkeyPress()
        {
            try
            {
                if (isReady)
                {
                    long length = -1;
                    if (radioButton_Easy.Checked)
                    {
                        length = GlobalChart.notes.easy.Length;
                        noteList = GlobalChart.notes.easy;
                    }
                    else if (radioButton_Normal.Checked)
                    {
                        length = GlobalChart.notes.normal.Length;
                        noteList = GlobalChart.notes.normal;
                    }
                    else if (radioButton_Hard.Checked)
                    {
                        length = GlobalChart.notes.hard.Length;
                        noteList = GlobalChart.notes.hard;
                    }
                    else if (radioButton_Erect.Checked)
                    {
                        length = GlobalChart.notes.erect.Length;
                        noteList = GlobalChart.notes.erect;
                    }
                    else if (radioButton_Nightmare.Checked)
                    {
                        length = GlobalChart.notes.nightmare.Length;
                        noteList = GlobalChart.notes.nightmare;
                    }                    

                    if (length != -1)
                    {
                        for (long i = 0; i < length; i++)
                        {
                            long ind = i;
                            Task.Run(() => PlayNote(ind));
                        }
                        isReady = false;
                    }
                    else
                    {
                        throw new Exception($"非法的选择");
                    }

                    isReady = false;
                }
            }
            catch (Exception ex)
            {
                isReady = false;
                MessageBox.Show($"=====DISASTER ERROR=====\n\n发生了灾难性错误，程序即将退出\n\n{ex}", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Application.Exit();
            }
            
        }

        private async void PlayNote(long index)
        {
            try
            {
                Keys key = Keys.Left;
                await Task.Delay(TimeSpan.FromMilliseconds(noteList[index].t - noteList[0].t));

                if (noteList[index].d == 0)
                {
                    key = Keys.Left;
                }
                else if (noteList[index].d == 1)
                {
                    key = Keys.Down;
                }
                else if (noteList[index].d == 2)
                {
                    key = Keys.Up;
                }
                else if (noteList[index].d == 3)
                {
                    key = Keys.Right;
                }
                else
                {
                    return;
                }

                if (noteList[index].l != 0)
                {
                    InputManager.Keyboard.KeyDown(key);
                    await Task.Delay(TimeSpan.FromMilliseconds(noteList[index].l + 20));
                    InputManager.Keyboard.KeyUp(key);
                }
                else
                {
                    InputManager.Keyboard.KeyPress(key, 100);
                }


            }
            catch (Exception ex)
            {
                MessageBox.Show($"=====DISASTER ERROR=====\n\n发生了灾难性错误，程序即将退出\n\n{ex}", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Application.Exit();
            }
        }

        private void button_Stop_Click(object sender, EventArgs e)
        {
            Process.Start(Application.ExecutablePath);
            Application.Exit();
        }
    }
}
