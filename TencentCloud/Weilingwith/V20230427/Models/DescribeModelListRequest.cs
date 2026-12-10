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

namespace TencentCloud.Weilingwith.V20230427.Models
{
    using System.Collections.Generic;

    public class DescribeModelListRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 工作空间id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WorkspaceId")]
        public long? WorkspaceId{ get; set; }

        /// <summary>
        /// 分页查询，第几页，大于0
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PageNumber")]
        public long? PageNumber{ get; set; }

        /// <summary>
        /// 每页条数，大于0
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PageSize")]
        public long? PageSize{ get; set; }

        /// <summary>
        /// 应用token
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ApplicationToken")]
        public string ApplicationToken{ get; set; }

        /// <summary>
        /// 设备类型
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DeviceTypeSet")]
        public string[] DeviceTypeSet{ get; set; }

        /// <summary>
        /// 产品 pid
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProductIdSet")]
        public long?[] ProductIdSet{ get; set; }

        /// <summary>
        /// 模型id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModelIdSet")]
        public string[] ModelIdSet{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "WorkspaceId", this.WorkspaceId);
            this.SetParamSimple(map, prefix + "PageNumber", this.PageNumber);
            this.SetParamSimple(map, prefix + "PageSize", this.PageSize);
            this.SetParamSimple(map, prefix + "ApplicationToken", this.ApplicationToken);
            this.SetParamArraySimple(map, prefix + "DeviceTypeSet.", this.DeviceTypeSet);
            this.SetParamArraySimple(map, prefix + "ProductIdSet.", this.ProductIdSet);
            this.SetParamArraySimple(map, prefix + "ModelIdSet.", this.ModelIdSet);
        }
    }
}

