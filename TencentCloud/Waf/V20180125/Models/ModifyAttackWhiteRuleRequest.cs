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

    public class ModifyAttackWhiteRuleRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 规则序号
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RuleId")]
        public ulong? RuleId{ get; set; }

        /// <summary>
        /// 域名
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Domain")]
        public string Domain{ get; set; }

        /// <summary>
        /// 规则状态，0表示关闭，1表示开启
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public ulong? Status{ get; set; }

        /// <summary>
        /// 匹配规则项列表
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Rules")]
        public UserWhiteRuleItem[] Rules{ get; set; }

        /// <summary>
        /// 规则Id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SignatureId")]
        public string SignatureId{ get; set; }

        /// <summary>
        /// 编辑的加白的规则ID列表
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SignatureIds")]
        public string[] SignatureIds{ get; set; }

        /// <summary>
        /// 加白的大类规则ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TypeIds")]
        public string[] TypeIds{ get; set; }

        /// <summary>
        /// 0表示按照特定规则ID加白, 1表示按照规则类型加白
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Mode")]
        public long? Mode{ get; set; }

        /// <summary>
        /// 规则名
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "RuleId", this.RuleId);
            this.SetParamSimple(map, prefix + "Domain", this.Domain);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamArrayObj(map, prefix + "Rules.", this.Rules);
            this.SetParamSimple(map, prefix + "SignatureId", this.SignatureId);
            this.SetParamArraySimple(map, prefix + "SignatureIds.", this.SignatureIds);
            this.SetParamArraySimple(map, prefix + "TypeIds.", this.TypeIds);
            this.SetParamSimple(map, prefix + "Mode", this.Mode);
            this.SetParamSimple(map, prefix + "Name", this.Name);
        }
    }
}

