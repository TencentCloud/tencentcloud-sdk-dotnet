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

namespace TencentCloud.Ckafka.V20190819.Models
{
    using System.Collections.Generic;

    public class ClusterInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 集群Id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClusterId")]
        public long? ClusterId{ get; set; }

        /// <summary>
        /// 集群名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClusterName")]
        public string ClusterName{ get; set; }

        /// <summary>
        /// 集群最大磁盘 单位GB
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MaxDiskSize")]
        public long? MaxDiskSize{ get; set; }

        /// <summary>
        /// 集群最大带宽 单位MB/s
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MaxBandWidth")]
        public long? MaxBandWidth{ get; set; }

        /// <summary>
        /// 集群当前可用磁盘  单位GB
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AvailableDiskSize")]
        public long? AvailableDiskSize{ get; set; }

        /// <summary>
        /// 集群当前可用带宽 单位MB/s
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AvailableBandWidth")]
        public long? AvailableBandWidth{ get; set; }

        /// <summary>
        /// 集群所属可用区，表明集群归属的可用区
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ZoneId")]
        public long? ZoneId{ get; set; }

        /// <summary>
        /// 集群节点所在的可用区，若该集群为跨可用区集群，则包含该集群节点所在的多个可用区。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ZoneIds")]
        public long?[] ZoneIds{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ClusterId", this.ClusterId);
            this.SetParamSimple(map, prefix + "ClusterName", this.ClusterName);
            this.SetParamSimple(map, prefix + "MaxDiskSize", this.MaxDiskSize);
            this.SetParamSimple(map, prefix + "MaxBandWidth", this.MaxBandWidth);
            this.SetParamSimple(map, prefix + "AvailableDiskSize", this.AvailableDiskSize);
            this.SetParamSimple(map, prefix + "AvailableBandWidth", this.AvailableBandWidth);
            this.SetParamSimple(map, prefix + "ZoneId", this.ZoneId);
            this.SetParamArraySimple(map, prefix + "ZoneIds.", this.ZoneIds);
        }
    }
}

