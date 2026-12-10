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

namespace TencentCloud.Tcr.V20190924.Models
{
    using System.Collections.Generic;

    public class DescribeServiceAccountsRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 实例Id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RegistryId")]
        public string RegistryId{ get; set; }

        /// <summary>
        /// 列出所有服务级账号
        /// </summary>
        [Newtonsoft.Json.JsonProperty("All")]
        public bool? All{ get; set; }

        /// <summary>
        /// 是否填充权限信息
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EmbedPermission")]
        public bool? EmbedPermission{ get; set; }

        /// <summary>
        /// 过滤条件，key 目前只支持ServiceAccountName
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Filters")]
        public Filter[] Filters{ get; set; }

        /// <summary>
        /// 偏移量,默认0
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Offset")]
        public long? Offset{ get; set; }

        /// <summary>
        /// 最大输出条数，默认20，最大为100（超出最大值，调整到最大值）
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Limit")]
        public long? Limit{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "RegistryId", this.RegistryId);
            this.SetParamSimple(map, prefix + "All", this.All);
            this.SetParamSimple(map, prefix + "EmbedPermission", this.EmbedPermission);
            this.SetParamArrayObj(map, prefix + "Filters.", this.Filters);
            this.SetParamSimple(map, prefix + "Offset", this.Offset);
            this.SetParamSimple(map, prefix + "Limit", this.Limit);
        }
    }
}

