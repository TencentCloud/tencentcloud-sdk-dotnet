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

namespace TencentCloud.Rum.V20210622.Models
{
    using System.Collections.Generic;

    public class DescribeTopIssuesRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>产品Id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProductId")]
        public string ProductId{ get; set; }

        /// <summary>
        /// <p>需要对比的查询条件，没有则不填</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Compare")]
        public CompareCondition Compare{ get; set; }

        /// <summary>
        /// <p>查询条件</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Condition")]
        public CompareCondition Condition{ get; set; }

        /// <summary>
        /// <p>问题类型</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IssueType")]
        public long? IssueType{ get; set; }

        /// <summary>
        /// <p>排序字段</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SortField")]
        public string SortField{ get; set; }

        /// <summary>
        /// <p>排序方式</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SortType")]
        public string SortType{ get; set; }

        /// <summary>
        /// <p>topN</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TopNum")]
        public long? TopNum{ get; set; }

        /// <summary>
        /// <p>拓展字段</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExtraData")]
        public string ExtraData{ get; set; }

        /// <summary>
        /// <p>请求头</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RequestHeader")]
        public string RequestHeader{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ProductId", this.ProductId);
            this.SetParamObj(map, prefix + "Compare.", this.Compare);
            this.SetParamObj(map, prefix + "Condition.", this.Condition);
            this.SetParamSimple(map, prefix + "IssueType", this.IssueType);
            this.SetParamSimple(map, prefix + "SortField", this.SortField);
            this.SetParamSimple(map, prefix + "SortType", this.SortType);
            this.SetParamSimple(map, prefix + "TopNum", this.TopNum);
            this.SetParamSimple(map, prefix + "ExtraData", this.ExtraData);
            this.SetParamSimple(map, prefix + "RequestHeader", this.RequestHeader);
        }
    }
}

