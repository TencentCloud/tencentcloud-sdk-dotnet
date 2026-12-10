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

    public class CheckBashRuleParamsRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>校验内容 Name或Rule ，两个都要校验时逗号分割</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CheckField")]
        public string CheckField{ get; set; }

        /// <summary>
        /// <p>在事件列表中新增白名时需要提交事件ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EventId")]
        public ulong? EventId{ get; set; }

        /// <summary>
        /// <p>填入的规则名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// <p>用户填入的正则表达式：&quot;正则表达式&quot; 需与 &quot;提交EventId对应的命令内容&quot; 相匹配</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Rule")]
        public string Rule{ get; set; }

        /// <summary>
        /// <p>编辑时传的规则id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Id")]
        public ulong? Id{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "CheckField", this.CheckField);
            this.SetParamSimple(map, prefix + "EventId", this.EventId);
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "Rule", this.Rule);
            this.SetParamSimple(map, prefix + "Id", this.Id);
        }
    }
}

