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

namespace TencentCloud.Fwm.V20250611.Models
{
    using System.Collections.Generic;

    public class DescribeAclTemplatesRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Filters 统一筛选条件，支持以下 Name：      </p><ul><li>&quot;Scope&quot;        Values=[&quot;1&quot;]          可使用范围: 1-边界防火墙, 2-企业安全组（不传=全部）       </li><li>&quot;TemplateType&quot; Values=[&quot;1&quot;]          模板类型: 1-IP, 5-域名, 6-端口（不传=全部）     </li><li>&quot;TemplateId&quot;   Values=[&quot;fwmipt-xxx&quot;] 模板ID（OperatorType=9 模糊 / 1,7 精确）     </li><li>&quot;TemplateName&quot; Values=[&quot;xxx&quot;]        模板名称（OperatorType=9 模糊 / 1,7 精确）     </li><li>&quot;TemplateDesc&quot; Values=[&quot;xxx&quot;]        模板描述（同上）     </li><li>&quot;Common&quot;       Values=[&quot;关键词&quot;]     名称/ID/描述 全局模糊   OperatorType: 1=等于, 7=in, 9=模糊匹配。</li><li>不传或空数组时返回该 admin 名下全部模板。</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Filters")]
        public CommonFilter[] Filters{ get; set; }

        /// <summary>
        /// <p>分页偏移，默认0</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Offset")]
        public long? Offset{ get; set; }

        /// <summary>
        /// <p>分页大小，默认20，最大100</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Limit")]
        public long? Limit{ get; set; }

        /// <summary>
        /// <p>排序顺序 ASC DESC</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Order")]
        public string Order{ get; set; }

        /// <summary>
        /// <p>排序字段 CreateTime/UpadteTime/ReplicaCount</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("By")]
        public string By{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamArrayObj(map, prefix + "Filters.", this.Filters);
            this.SetParamSimple(map, prefix + "Offset", this.Offset);
            this.SetParamSimple(map, prefix + "Limit", this.Limit);
            this.SetParamSimple(map, prefix + "Order", this.Order);
            this.SetParamSimple(map, prefix + "By", this.By);
        }
    }
}

