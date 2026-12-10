/*
 * Copyright (c) 2018-2025 Tencent. All Rights Reserved.
 *
 * Licensed under the Apache License, Version 2.0 (the "License");
 * you may not use this file except in compliance with the License.
 * You may obtain a copy of the License at
 *
 *     http://www.apache.org/licenses/LICENSE-2.0
 *
 * Unless required by applicable law or agreed to in writing,
 * software distributed under the License is distributed on an
 * "AS IS" BASIS, WITHOUT WARRANTIES OR CONDITIONS OF ANY
 * KIND, either express or implied.  See the License for the
 * specific language governing permissions and limitations
 * under the License.
 */

namespace TencentCloud.Dsgc.V20190723.Models
{
    using System.Collections.Generic;

    public class ReportInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 任务id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Id")]
        public ulong? Id{ get; set; }

        /// <summary>
        /// 报告名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ReportName")]
        public string ReportName{ get; set; }

        /// <summary>
        /// 报告类型（AssetSorting:资产梳理）
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ReportType")]
        public string ReportType{ get; set; }

        /// <summary>
        /// 报告周期（0单次 1每天 2每周 3每月）
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ReportPeriod")]
        public ulong? ReportPeriod{ get; set; }

        /// <summary>
        /// 执行计划 （0:单次报告 1:定时报告）
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ReportPlan")]
        public ulong? ReportPlan{ get; set; }

        /// <summary>
        /// 报告导出状态（Success 成功, Failed 失败, InProgress 进行中）
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ReportStatus")]
        public string ReportStatus{ get; set; }

        /// <summary>
        /// 任务下次启动时间
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TimingStartTime")]
        public string TimingStartTime{ get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateTime")]
        public string CreateTime{ get; set; }

        /// <summary>
        /// 完成时间
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FinishedTime")]
        public string FinishedTime{ get; set; }

        /// <summary>
        /// 子账号uin
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubUin")]
        public string SubUin{ get; set; }

        /// <summary>
        /// 失败信息
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FailedMessage")]
        public string FailedMessage{ get; set; }

        /// <summary>
        /// 是否启用（0：否 1：是）
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Enable")]
        public ulong? Enable{ get; set; }

        /// <summary>
        /// 识别模板名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ComplianceName")]
        public string ComplianceName{ get; set; }

        /// <summary>
        /// 进度百分比
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProgressPercent")]
        public ulong? ProgressPercent{ get; set; }

        /// <summary>
        /// 报告模板名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ReportTemplateName")]
        public string ReportTemplateName{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Id", this.Id);
            this.SetParamSimple(map, prefix + "ReportName", this.ReportName);
            this.SetParamSimple(map, prefix + "ReportType", this.ReportType);
            this.SetParamSimple(map, prefix + "ReportPeriod", this.ReportPeriod);
            this.SetParamSimple(map, prefix + "ReportPlan", this.ReportPlan);
            this.SetParamSimple(map, prefix + "ReportStatus", this.ReportStatus);
            this.SetParamSimple(map, prefix + "TimingStartTime", this.TimingStartTime);
            this.SetParamSimple(map, prefix + "CreateTime", this.CreateTime);
            this.SetParamSimple(map, prefix + "FinishedTime", this.FinishedTime);
            this.SetParamSimple(map, prefix + "SubUin", this.SubUin);
            this.SetParamSimple(map, prefix + "FailedMessage", this.FailedMessage);
            this.SetParamSimple(map, prefix + "Enable", this.Enable);
            this.SetParamSimple(map, prefix + "ComplianceName", this.ComplianceName);
            this.SetParamSimple(map, prefix + "ProgressPercent", this.ProgressPercent);
            this.SetParamSimple(map, prefix + "ReportTemplateName", this.ReportTemplateName);
        }
    }
}

