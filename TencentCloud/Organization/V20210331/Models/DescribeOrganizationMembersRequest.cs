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

namespace TencentCloud.Organization.V20210331.Models
{
    using System.Collections.Generic;

    public class DescribeOrganizationMembersRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 偏移量。取值是limit的整数倍，默认值 : 0
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Offset")]
        public ulong? Offset{ get; set; }

        /// <summary>
        /// 限制数目。取值范围：1~50，默认值：10
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Limit")]
        public ulong? Limit{ get; set; }

        /// <summary>
        /// 国际站：en，国内站：zh
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Lang")]
        public string Lang{ get; set; }

        /// <summary>
        /// 成员名称或者成员ID搜索。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SearchKey")]
        public string SearchKey{ get; set; }

        /// <summary>
        /// 主体名称搜索。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AuthName")]
        public string AuthName{ get; set; }

        /// <summary>
        /// 可信服务产品简称。可信服务管理员查询时必须指定
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Product")]
        public string Product{ get; set; }

        /// <summary>
        /// 成员标签搜索列表，最大10个
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Tags")]
        public Tag[] Tags{ get; set; }

        /// <summary>
        /// 组织单元ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NodeId")]
        public ulong? NodeId{ get; set; }

        /// <summary>
        /// 组织单元名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NodeName")]
        public string NodeName{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Offset", this.Offset);
            this.SetParamSimple(map, prefix + "Limit", this.Limit);
            this.SetParamSimple(map, prefix + "Lang", this.Lang);
            this.SetParamSimple(map, prefix + "SearchKey", this.SearchKey);
            this.SetParamSimple(map, prefix + "AuthName", this.AuthName);
            this.SetParamSimple(map, prefix + "Product", this.Product);
            this.SetParamArrayObj(map, prefix + "Tags.", this.Tags);
            this.SetParamSimple(map, prefix + "NodeId", this.NodeId);
            this.SetParamSimple(map, prefix + "NodeName", this.NodeName);
        }
    }
}

