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

namespace TencentCloud.Cdb.V20170320.Models
{
    using System.Collections.Generic;

    public class DescribeAuditInstanceListRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>实例审计开启的状态。1-已开启审计；0-未开启审计。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AuditSwitch")]
        public long? AuditSwitch{ get; set; }

        /// <summary>
        /// <p>查询实例列表的过滤条件。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Filters")]
        public AuditInstanceFilters[] Filters{ get; set; }

        /// <summary>
        /// <p>实例的审计规则模式。1-规则审计；0-全审计。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AuditMode")]
        public long? AuditMode{ get; set; }

        /// <summary>
        /// <p>单次请求返回的数量。默认值为30，最大值为 20000。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Limit")]
        public ulong? Limit{ get; set; }

        /// <summary>
        /// <p>偏移量，默认值为 0。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Offset")]
        public ulong? Offset{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "AuditSwitch", this.AuditSwitch);
            this.SetParamArrayObj(map, prefix + "Filters.", this.Filters);
            this.SetParamSimple(map, prefix + "AuditMode", this.AuditMode);
            this.SetParamSimple(map, prefix + "Limit", this.Limit);
            this.SetParamSimple(map, prefix + "Offset", this.Offset);
        }
    }
}

