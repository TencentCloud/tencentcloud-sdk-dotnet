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

namespace TencentCloud.Iotexplorer.V20190423.Models
{
    using System.Collections.Generic;

    public class TopicRule : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>规则名称。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RuleName")]
        public string RuleName{ get; set; }

        /// <summary>
        /// <p>规则的SQL语句，如： SELECT * FROM &#39;pid/dname/event&#39;，然后对其进行base64编码，得：U0VMRUNUICogRlJPTSAncGlkL2RuYW1lL2V2ZW50Jw==</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Sql")]
        public string Sql{ get; set; }

        /// <summary>
        /// <p>规则描述。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Description")]
        public string Description{ get; set; }

        /// <summary>
        /// <p>行为的JSON字符串。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Actions")]
        public string Actions{ get; set; }

        /// <summary>
        /// <p>是否禁用规则</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RuleDisabled")]
        public bool? RuleDisabled{ get; set; }

        /// <summary>
        /// <p>实例id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceId")]
        public string InstanceId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "RuleName", this.RuleName);
            this.SetParamSimple(map, prefix + "Sql", this.Sql);
            this.SetParamSimple(map, prefix + "Description", this.Description);
            this.SetParamSimple(map, prefix + "Actions", this.Actions);
            this.SetParamSimple(map, prefix + "RuleDisabled", this.RuleDisabled);
            this.SetParamSimple(map, prefix + "InstanceId", this.InstanceId);
        }
    }
}

