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

namespace TencentCloud.Apm.V20210622.Models
{
    using System.Collections.Generic;

    public class DescribeApmInstancesRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Tag 列表</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Tags")]
        public ApmTag[] Tags{ get; set; }

        /// <summary>
        /// <p>按业务系统名过滤，支持模糊检索</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceName")]
        public string InstanceName{ get; set; }

        /// <summary>
        /// <p>按业务系统 ID 过滤，支持模糊检索</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceId")]
        public string InstanceId{ get; set; }

        /// <summary>
        /// <p>按业务系统 ID 过滤</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceIds")]
        public string[] InstanceIds{ get; set; }

        /// <summary>
        /// <p>是否查询官方 Demo 业务系统（0=非 Demo 业务系统，1=Demo 业务系统，默认为0）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DemoInstanceFlag")]
        public long? DemoInstanceFlag{ get; set; }

        /// <summary>
        /// <p>是否查询全地域业务系统（0=不查询全地域，1=查询全地域，默认为0）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AllRegionsFlag")]
        public long? AllRegionsFlag{ get; set; }

        /// <summary>
        /// <p>页码，从1开始</p><p>单位：页</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PageIndex")]
        public long? PageIndex{ get; set; }

        /// <summary>
        /// <p>每页数量，默认20，最大100</p><p>单位：个</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PageSize")]
        public long? PageSize{ get; set; }

        /// <summary>
        /// <p>搜索参数（OR 匹配 Name / InstanceKey）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Keyword")]
        public string Keyword{ get; set; }

        /// <summary>
        /// <p>排序类型：ASC | DESC</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OrderDirection")]
        public string OrderDirection{ get; set; }

        /// <summary>
        /// <p>排序字段：ServiceCount / TotalCount</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OrderBy")]
        public string OrderBy{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamArrayObj(map, prefix + "Tags.", this.Tags);
            this.SetParamSimple(map, prefix + "InstanceName", this.InstanceName);
            this.SetParamSimple(map, prefix + "InstanceId", this.InstanceId);
            this.SetParamArraySimple(map, prefix + "InstanceIds.", this.InstanceIds);
            this.SetParamSimple(map, prefix + "DemoInstanceFlag", this.DemoInstanceFlag);
            this.SetParamSimple(map, prefix + "AllRegionsFlag", this.AllRegionsFlag);
            this.SetParamSimple(map, prefix + "PageIndex", this.PageIndex);
            this.SetParamSimple(map, prefix + "PageSize", this.PageSize);
            this.SetParamSimple(map, prefix + "Keyword", this.Keyword);
            this.SetParamSimple(map, prefix + "OrderDirection", this.OrderDirection);
            this.SetParamSimple(map, prefix + "OrderBy", this.OrderBy);
        }
    }
}

