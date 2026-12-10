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

namespace TencentCloud.Cynosdb.V20190107.Models
{
    using System.Collections.Generic;

    public class DescribeClusterStorageAutoExpandResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>存储使用率阈值</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StorageUsageThreshold")]
        public long? StorageUsageThreshold{ get; set; }

        /// <summary>
        /// <p>扩容步长</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExpandStep")]
        public long? ExpandStep{ get; set; }

        /// <summary>
        /// <p>最大存储上限</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MaxStorageLimit")]
        public long? MaxStorageLimit{ get; set; }

        /// <summary>
        /// <p>是否开启：yes-开启，no-关闭</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StorageAutoExpand")]
        public string StorageAutoExpand{ get; set; }

        /// <summary>
        /// 唯一请求 ID，由服务端生成，每次请求都会返回（若请求因其他原因未能抵达服务端，则该次请求不会获得 RequestId）。定位问题时需要提供该次请求的 RequestId。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RequestId")]
        public string RequestId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "StorageUsageThreshold", this.StorageUsageThreshold);
            this.SetParamSimple(map, prefix + "ExpandStep", this.ExpandStep);
            this.SetParamSimple(map, prefix + "MaxStorageLimit", this.MaxStorageLimit);
            this.SetParamSimple(map, prefix + "StorageAutoExpand", this.StorageAutoExpand);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

