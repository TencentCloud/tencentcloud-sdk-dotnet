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

    public class DescribeIssuesListRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>产品Id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProductId")]
        public string ProductId{ get; set; }

        /// <summary>
        /// <p>接口调试专用，当 token 为空时，以这里的 value 作为筛选表单信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FormList")]
        public string FormList{ get; set; }

        /// <summary>
        /// <p>接口调试专用，对比模式下条件A，当 token 为空时，以这里的 value 作为筛选表单信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FormListA")]
        public string FormListA{ get; set; }

        /// <summary>
        /// <p>接口调试专用，对比模式下条件B，当 token 为空时，以这里的 value 作为筛选表单信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FormListB")]
        public string FormListB{ get; set; }

        /// <summary>
        /// <p>提供给前端使用，当填写本字段时，会覆盖 form_list 的值</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ParamToken")]
        public string ParamToken{ get; set; }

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
        /// <p>每页数目</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PageSize")]
        public long? PageSize{ get; set; }

        /// <summary>
        /// <p>页码</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PageNumber")]
        public long? PageNumber{ get; set; }

        /// <summary>
        /// <p>问题对比列表模式下，用于标识是按照sort_field字段的A值排序还是B值还是ratio值</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SortABRatio")]
        public string SortABRatio{ get; set; }

        /// <summary>
        /// <p>模式：false:问题列表模式，true:对比列表模式</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Compare")]
        public bool? Compare{ get; set; }

        /// <summary>
        /// <p>对比状态 0:所有 1:新增 2：遗留 3:已解决</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CompareStatus")]
        public long? CompareStatus{ get; set; }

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
            this.SetParamSimple(map, prefix + "FormList", this.FormList);
            this.SetParamSimple(map, prefix + "FormListA", this.FormListA);
            this.SetParamSimple(map, prefix + "FormListB", this.FormListB);
            this.SetParamSimple(map, prefix + "ParamToken", this.ParamToken);
            this.SetParamSimple(map, prefix + "IssueType", this.IssueType);
            this.SetParamSimple(map, prefix + "SortField", this.SortField);
            this.SetParamSimple(map, prefix + "SortType", this.SortType);
            this.SetParamSimple(map, prefix + "PageSize", this.PageSize);
            this.SetParamSimple(map, prefix + "PageNumber", this.PageNumber);
            this.SetParamSimple(map, prefix + "SortABRatio", this.SortABRatio);
            this.SetParamSimple(map, prefix + "Compare", this.Compare);
            this.SetParamSimple(map, prefix + "CompareStatus", this.CompareStatus);
            this.SetParamSimple(map, prefix + "ExtraData", this.ExtraData);
            this.SetParamSimple(map, prefix + "RequestHeader", this.RequestHeader);
        }
    }
}

