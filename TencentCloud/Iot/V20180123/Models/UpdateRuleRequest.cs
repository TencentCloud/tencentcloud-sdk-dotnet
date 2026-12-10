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

namespace TencentCloud.Iot.V20180123.Models
{
    using System.Collections.Generic;

    public class UpdateRuleRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 规则Id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RuleId")]
        public string RuleId{ get; set; }

        /// <summary>
        /// 名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// 描述
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Description")]
        public string Description{ get; set; }

        /// <summary>
        /// 查询
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Query")]
        public RuleQuery Query{ get; set; }

        /// <summary>
        /// 转发动作列表
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Actions")]
        public Action[] Actions{ get; set; }

        /// <summary>
        /// 数据类型（0：文本，1：二进制）
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DataType")]
        public ulong? DataType{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "RuleId", this.RuleId);
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "Description", this.Description);
            this.SetParamObj(map, prefix + "Query.", this.Query);
            this.SetParamArrayObj(map, prefix + "Actions.", this.Actions);
            this.SetParamSimple(map, prefix + "DataType", this.DataType);
        }
    }
}

