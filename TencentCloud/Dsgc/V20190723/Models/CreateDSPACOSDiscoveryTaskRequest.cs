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

    public class CreateDSPACOSDiscoveryTaskRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// DSPA实例ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DspaId")]
        public string DspaId{ get; set; }

        /// <summary>
        /// 任务名称，1-60个字符，仅允许输入中文、英文字母、数字、'_'、'-'，并且开头和结尾需为中文、英文字母或者数字，Name不可重复
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// 数据源ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DataSourceId")]
        public string DataSourceId{ get; set; }

        /// <summary>
        /// 任务开关，0 关闭，1 启用
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Enable")]
        public long? Enable{ get; set; }

        /// <summary>
        /// 桶名
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Bucket")]
        public string Bucket{ get; set; }

        /// <summary>
        /// 执行计划， 0立即 1定时，选择“立即”时，扫描周期只能选择单次。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Plan")]
        public long? Plan{ get; set; }

        /// <summary>
        /// 扫描周期，0单次 1每天 2每周 3每月
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Period")]
        public long? Period{ get; set; }

        /// <summary>
        /// 待扫描文件类型，用逗号隔开，格式如：[".txt", ".csv", ".log", ".xml",".html", ".json"]。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FileTypes")]
        public string[] FileTypes{ get; set; }

        /// <summary>
        /// 文件大小上限，单位为KB，如1000, 目前单个文件最大只支持100MB（102400KB）
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FileSizeLimit")]
        public long? FileSizeLimit{ get; set; }

        /// <summary>
        /// 资源所在地域
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceRegion")]
        public string ResourceRegion{ get; set; }

        /// <summary>
        /// 任务描述，最大长度为1024个字符
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Description")]
        public string Description{ get; set; }

        /// <summary>
        /// 通用规则集开关，0 关闭，1 启用
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GeneralRuleSetEnable")]
        public long? GeneralRuleSetEnable{ get; set; }

        /// <summary>
        /// 合规组ID列表，最多支持添加5个
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ComplianceGroupIds")]
        public long?[] ComplianceGroupIds{ get; set; }

        /// <summary>
        /// 任务定时启动时间，格式如：2006-01-02 15:04:05
        /// 当执行计划（Plan字段）为”立即“时，定时启动时间不会生效，此场景下给该字段传值不会被保存。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TimingStartTime")]
        public string TimingStartTime{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "DspaId", this.DspaId);
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "DataSourceId", this.DataSourceId);
            this.SetParamSimple(map, prefix + "Enable", this.Enable);
            this.SetParamSimple(map, prefix + "Bucket", this.Bucket);
            this.SetParamSimple(map, prefix + "Plan", this.Plan);
            this.SetParamSimple(map, prefix + "Period", this.Period);
            this.SetParamArraySimple(map, prefix + "FileTypes.", this.FileTypes);
            this.SetParamSimple(map, prefix + "FileSizeLimit", this.FileSizeLimit);
            this.SetParamSimple(map, prefix + "ResourceRegion", this.ResourceRegion);
            this.SetParamSimple(map, prefix + "Description", this.Description);
            this.SetParamSimple(map, prefix + "GeneralRuleSetEnable", this.GeneralRuleSetEnable);
            this.SetParamArraySimple(map, prefix + "ComplianceGroupIds.", this.ComplianceGroupIds);
            this.SetParamSimple(map, prefix + "TimingStartTime", this.TimingStartTime);
        }
    }
}

