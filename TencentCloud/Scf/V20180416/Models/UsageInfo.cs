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

    public class UsageInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 命名空间个数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NamespacesCount")]
        public long? NamespacesCount{ get; set; }

        /// <summary>
        /// 命名空间详情
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Namespace")]
        public NamespaceUsage[] Namespace{ get; set; }

        /// <summary>
        /// 当前地域用户并发内存配额上限
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TotalConcurrencyMem")]
        public long? TotalConcurrencyMem{ get; set; }

        /// <summary>
        /// 当前地域用户已配置并发内存额度
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TotalAllocatedConcurrencyMem")]
        public long? TotalAllocatedConcurrencyMem{ get; set; }

        /// <summary>
        /// 用户实际配置的账号并发配额
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UserConcurrencyMemLimit")]
        public long? UserConcurrencyMemLimit{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "NamespacesCount", this.NamespacesCount);
            this.SetParamArrayObj(map, prefix + "Namespace.", this.Namespace);
            this.SetParamSimple(map, prefix + "TotalConcurrencyMem", this.TotalConcurrencyMem);
            this.SetParamSimple(map, prefix + "TotalAllocatedConcurrencyMem", this.TotalAllocatedConcurrencyMem);
            this.SetParamSimple(map, prefix + "UserConcurrencyMemLimit", this.UserConcurrencyMemLimit);
        }
    }
}

