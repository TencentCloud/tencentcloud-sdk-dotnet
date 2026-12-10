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

namespace TencentCloud.Scf.V20180416.Models
{
    using System.Collections.Generic;

    public class ListNamespacesRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>返回数据长度，取值为非负整数，默认值为 20。传入 0 时返回空列表，TotalCount 仍返回符合条件的命名空间总数。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Limit")]
        public long? Limit{ get; set; }

        /// <summary>
        /// 数据的偏移量，默认值为 0
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Offset")]
        public long? Offset{ get; set; }

        /// <summary>
        /// 根据哪个字段进行返回结果排序,支持以下字段：Name,Updatetime
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Orderby")]
        public string Orderby{ get; set; }

        /// <summary>
        /// 以升序还是降序的方式返回结果，可选值 ASC 和 DESC
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Order")]
        public string Order{ get; set; }

        /// <summary>
        /// 关键字匹配搜索，Key 可选值为 Namespace 和 Description，多个搜索条件之间是与的关系
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SearchKey")]
        public SearchKey[] SearchKey{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Limit", this.Limit);
            this.SetParamSimple(map, prefix + "Offset", this.Offset);
            this.SetParamSimple(map, prefix + "Orderby", this.Orderby);
            this.SetParamSimple(map, prefix + "Order", this.Order);
            this.SetParamArrayObj(map, prefix + "SearchKey.", this.SearchKey);
        }
    }
}

