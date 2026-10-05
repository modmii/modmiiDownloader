// SPDX-FileCopyrightText: 2026 ModMii
// SPDX-License-Identifier: GPL-3.0-or-later

#nullable disable

namespace ModMiiDownloader.Forms
{
    partial class SearchForm
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.TextBox txtQuery;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnRemove;
        private ModMiiDownloader.Controls.DownloadListSection secResults;
        private ModMiiDownloader.Controls.DownloadListSection secQueue;
        private System.Windows.Forms.Button btnDone;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.txtQuery = new System.Windows.Forms.TextBox();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnRemove = new System.Windows.Forms.Button();
            this.secResults = new ModMiiDownloader.Controls.DownloadListSection();
            this.secQueue = new ModMiiDownloader.Controls.DownloadListSection();
            this.btnDone = new System.Windows.Forms.Button();
            this.SuspendLayout();
            //
            // txtQuery
            //
            this.txtQuery.Location = new System.Drawing.Point(10, 10);
            this.txtQuery.Name = "txtQuery";
            this.txtQuery.Size = new System.Drawing.Size(430, 23);
            this.txtQuery.TabIndex = 0;
            //
            // btnAdd
            //
            this.btnAdd.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnAdd.Location = new System.Drawing.Point(10, 41);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(212, 30);
            this.btnAdd.TabIndex = 1;
            this.btnAdd.Text = "Add Selected";
            this.btnAdd.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnAdd.UseVisualStyleBackColor = true;
            //
            // btnRemove
            //
            this.btnRemove.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnRemove.Location = new System.Drawing.Point(228, 41);
            this.btnRemove.Name = "btnRemove";
            this.btnRemove.Size = new System.Drawing.Size(212, 30);
            this.btnRemove.TabIndex = 2;
            this.btnRemove.Text = "Remove Selected";
            this.btnRemove.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnRemove.UseVisualStyleBackColor = true;
            //
            // secResults
            //
            this.secResults.Location = new System.Drawing.Point(10, 79);
            this.secResults.Name = "secResults";
            this.secResults.Size = new System.Drawing.Size(212, 320);
            this.secResults.TabIndex = 3;
            this.secResults.TabStop = false;
            this.secResults.Text = "Results";
            //
            // secQueue
            //
            this.secQueue.Location = new System.Drawing.Point(228, 79);
            this.secQueue.Name = "secQueue";
            this.secQueue.Size = new System.Drawing.Size(212, 320);
            this.secQueue.TabIndex = 4;
            this.secQueue.TabStop = false;
            this.secQueue.Text = "Queue";
            //
            // btnDone
            //
            this.btnDone.Location = new System.Drawing.Point(10, 407);
            this.btnDone.Name = "btnDone";
            this.btnDone.Size = new System.Drawing.Size(430, 30);
            this.btnDone.TabIndex = 5;
            this.btnDone.Text = "Done";
            this.btnDone.UseVisualStyleBackColor = true;
            //
            // SearchForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(450, 450);
            this.Controls.Add(this.txtQuery);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.btnRemove);
            this.Controls.Add(this.secResults);
            this.Controls.Add(this.secQueue);
            this.Controls.Add(this.btnDone);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "SearchForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Search";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
