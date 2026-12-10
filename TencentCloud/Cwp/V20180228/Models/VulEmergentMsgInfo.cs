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

namespace TencentCloud.Cwp.V20180228.Models
{
    using System.Collections.Generic;

    public class VulEmergentMsgInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 漏洞id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VulId")]
        public ulong? VulId{ get; set; }

        /// <summary>
        /// 漏洞披露时间
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PublishTime")]
        public string PublishTime{ get; set; }

        /// <summary>
        /// 漏洞名
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// 漏洞名,英文描述
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NameEn")]
        public string NameEn{ get; set; }

        /// <summary>
        /// 是否支持自动修复 0:不支持 >0: 支持
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SupportFix")]
        public long? SupportFix{ get; set; }

        /// <summary>
        /// 是否支持自动防御 0:不支持 1:支持
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SupportDefense")]
        public long? SupportDefense{ get; set; }

        /// <summary>
        /// KB对应的ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("KbId")]
        public ulong? KbId{ get; set; }

        /// <summary>
        /// KB号
        /// </summary>
        [Newtonsoft.Json.JsonProperty("KbNumber")]
        public string KbNumber{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "VulId", this.VulId);
            this.SetParamSimple(map, prefix + "PublishTime", this.PublishTime);
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "NameEn", this.NameEn);
            this.SetParamSimple(map, prefix + "SupportFix", this.SupportFix);
            this.SetParamSimple(map, prefix + "SupportDefense", this.SupportDefense);
            this.SetParamSimple(map, prefix + "KbId", this.KbId);
            this.SetParamSimple(map, prefix + "KbNumber", this.KbNumber);
        }
    }
}

