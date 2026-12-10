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

    public class ModifyBotStatusRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 类别
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Category")]
        public string Category{ get; set; }

        /// <summary>
        /// BOT模块开关状态，传入'0'表示关闭，'1'表示开启
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public string Status{ get; set; }

        /// <summary>
        /// 域名
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Domain")]
        public string Domain{ get; set; }

        /// <summary>
        /// 实例id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceID")]
        public string InstanceID{ get; set; }

        /// <summary>
        /// 是否是bot4.0版本
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsVersionFour")]
        public bool? IsVersionFour{ get; set; }

        /// <summary>
        /// 传入Bot版本号，场景化版本为"4.1.0"
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BotVersion")]
        public string BotVersion{ get; set; }

        /// <summary>
        /// 批量开启BOT开关的域名列表
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DomainList")]
        public string[] DomainList{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Category", this.Category);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "Domain", this.Domain);
            this.SetParamSimple(map, prefix + "InstanceID", this.InstanceID);
            this.SetParamSimple(map, prefix + "IsVersionFour", this.IsVersionFour);
            this.SetParamSimple(map, prefix + "BotVersion", this.BotVersion);
            this.SetParamArraySimple(map, prefix + "DomainList.", this.DomainList);
        }
    }
}

