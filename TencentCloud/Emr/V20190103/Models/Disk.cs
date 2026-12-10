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

namespace TencentCloud.Emr.V20190103.Models
{
    using System.Collections.Generic;

    public class Disk : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 数据盘类型，创建EMR容器集群实例可选
        /// <li> SSD云盘: CLOUD_SSD</li>
        /// <li>高效云盘: CLOUD_PREMIUM</li>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DiskType")]
        public string DiskType{ get; set; }

        /// <summary>
        /// 单块大小GB
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DiskCapacity")]
        public long? DiskCapacity{ get; set; }

        /// <summary>
        /// 数据盘数量
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DiskNumber")]
        public long? DiskNumber{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "DiskType", this.DiskType);
            this.SetParamSimple(map, prefix + "DiskCapacity", this.DiskCapacity);
            this.SetParamSimple(map, prefix + "DiskNumber", this.DiskNumber);
        }
    }
}

