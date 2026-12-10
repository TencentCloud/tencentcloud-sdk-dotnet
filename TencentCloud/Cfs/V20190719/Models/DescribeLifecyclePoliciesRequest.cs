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

namespace TencentCloud.Cfs.V20190719.Models
{
    using System.Collections.Generic;

    public class DescribeLifecyclePoliciesRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 生命周期管理策略名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LifecyclePolicyName")]
        public string LifecyclePolicyName{ get; set; }

        /// <summary>
        /// 每个分页包含的生命周期管理策略个数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PageSize")]
        public ulong? PageSize{ get; set; }

        /// <summary>
        /// 列表的分页页码
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PageNumber")]
        public ulong? PageNumber{ get; set; }

        /// <summary>
        /// 文件系统ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FileSystemId")]
        public string FileSystemId{ get; set; }

        /// <summary>
        /// 生命周期管理策略ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LifecyclePolicyID")]
        public string LifecyclePolicyID{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "LifecyclePolicyName", this.LifecyclePolicyName);
            this.SetParamSimple(map, prefix + "PageSize", this.PageSize);
            this.SetParamSimple(map, prefix + "PageNumber", this.PageNumber);
            this.SetParamSimple(map, prefix + "FileSystemId", this.FileSystemId);
            this.SetParamSimple(map, prefix + "LifecyclePolicyID", this.LifecyclePolicyID);
        }
    }
}

