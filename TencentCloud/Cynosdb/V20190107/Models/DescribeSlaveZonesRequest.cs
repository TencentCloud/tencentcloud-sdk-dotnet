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

    public class DescribeSlaveZonesRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 可用区
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Zone")]
        public string Zone{ get; set; }

        /// <summary>
        /// 云架集群ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OssClusterId")]
        public long? OssClusterId{ get; set; }

        /// <summary>
        /// 存储架构类型。枚举值：1.0/2.0  默认值：1.0
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StorageVersion")]
        public string StorageVersion{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Zone", this.Zone);
            this.SetParamSimple(map, prefix + "OssClusterId", this.OssClusterId);
            this.SetParamSimple(map, prefix + "StorageVersion", this.StorageVersion);
        }
    }
}

