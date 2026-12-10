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

namespace TencentCloud.Waf.V20180125.Models
{
    using System.Collections.Generic;

    public class UserSignatureRule : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 特征ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ID")]
        public string ID{ get; set; }

        /// <summary>
        /// 规则开关
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public long? Status{ get; set; }

        /// <summary>
        /// 主类ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MainClassID")]
        public string MainClassID{ get; set; }

        /// <summary>
        /// 子类ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubClassID")]
        public string SubClassID{ get; set; }

        /// <summary>
        /// CVE ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CveID")]
        public string CveID{ get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateTime")]
        public string CreateTime{ get; set; }

        /// <summary>
        /// 更新时间
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModifyTime")]
        public string ModifyTime{ get; set; }

        /// <summary>
        /// 主类名字，根据Language字段输出中文/英文
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MainClassName")]
        public string MainClassName{ get; set; }

        /// <summary>
        /// 子类名字，根据Language字段输出中文/英文，若子类id为00000000，此字段为空
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubClassName")]
        public string SubClassName{ get; set; }

        /// <summary>
        /// 规则描述
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Description")]
        public string Description{ get; set; }

        /// <summary>
        /// 0/1
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Reason")]
        public long? Reason{ get; set; }

        /// <summary>
        /// 1: 高危 2:中危 3:低危
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RiskLevel")]
        public long? RiskLevel{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ID", this.ID);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "MainClassID", this.MainClassID);
            this.SetParamSimple(map, prefix + "SubClassID", this.SubClassID);
            this.SetParamSimple(map, prefix + "CveID", this.CveID);
            this.SetParamSimple(map, prefix + "CreateTime", this.CreateTime);
            this.SetParamSimple(map, prefix + "ModifyTime", this.ModifyTime);
            this.SetParamSimple(map, prefix + "MainClassName", this.MainClassName);
            this.SetParamSimple(map, prefix + "SubClassName", this.SubClassName);
            this.SetParamSimple(map, prefix + "Description", this.Description);
            this.SetParamSimple(map, prefix + "Reason", this.Reason);
            this.SetParamSimple(map, prefix + "RiskLevel", this.RiskLevel);
        }
    }
}

