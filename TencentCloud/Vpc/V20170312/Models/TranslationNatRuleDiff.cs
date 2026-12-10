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

namespace TencentCloud.Vpc.V20170312.Models
{
    using System.Collections.Generic;

    public class TranslationNatRuleDiff : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 转发规则目标，可选值"LOCAL","PEER"。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TranslationDirection")]
        public string TranslationDirection{ get; set; }

        /// <summary>
        /// 转换规则类型，可选值"NETWORK_LAYER","TRANSPORT_LAYER"。分别对应三层、四层。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TranslationType")]
        public string TranslationType{ get; set; }

        /// <summary>
        /// 转发规则映射后`IP`,当转发规则类型为四层时为`IP`池
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TranslationIp")]
        public string TranslationIp{ get; set; }

        /// <summary>
        /// 旧转发规则映射后`IP`,当转发规则类型为四层时为`IP`池
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OldTranslationIp")]
        public string OldTranslationIp{ get; set; }

        /// <summary>
        /// 转发规则描述。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Description")]
        public string Description{ get; set; }

        /// <summary>
        /// 新转发规则映射前`IP`,当转发规则类型为三层时有效
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OriginalIp")]
        public string OriginalIp{ get; set; }

        /// <summary>
        /// 旧转发规则映射前`IP`,当转发规则类型为三层时有效
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OldOriginalIp")]
        public string OldOriginalIp{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "TranslationDirection", this.TranslationDirection);
            this.SetParamSimple(map, prefix + "TranslationType", this.TranslationType);
            this.SetParamSimple(map, prefix + "TranslationIp", this.TranslationIp);
            this.SetParamSimple(map, prefix + "OldTranslationIp", this.OldTranslationIp);
            this.SetParamSimple(map, prefix + "Description", this.Description);
            this.SetParamSimple(map, prefix + "OriginalIp", this.OriginalIp);
            this.SetParamSimple(map, prefix + "OldOriginalIp", this.OldOriginalIp);
        }
    }
}

