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

    public class DescribeReplicationExecutionsRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 实例ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RegistryId")]
        public string RegistryId{ get; set; }

        /// <summary>
        /// 策略ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PolicyId")]
        public long? PolicyId{ get; set; }

        /// <summary>
        /// 复制实例ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ReplicationInstanceId")]
        public string ReplicationInstanceId{ get; set; }

        /// <summary>
        /// 页数，默认为1
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Page")]
        public long? Page{ get; set; }

        /// <summary>
        /// 每页展示个数，默认为100
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PageSize")]
        public long? PageSize{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "RegistryId", this.RegistryId);
            this.SetParamSimple(map, prefix + "PolicyId", this.PolicyId);
            this.SetParamSimple(map, prefix + "ReplicationInstanceId", this.ReplicationInstanceId);
            this.SetParamSimple(map, prefix + "Page", this.Page);
            this.SetParamSimple(map, prefix + "PageSize", this.PageSize);
        }
    }
}

