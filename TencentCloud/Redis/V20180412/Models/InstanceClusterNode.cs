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

namespace TencentCloud.Redis.V20180412.Models
{
    using System.Collections.Generic;

    public class InstanceClusterNode : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 节点组名称。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// 实例运行时节点 ID。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RunId")]
        public string RunId{ get; set; }

        /// <summary>
        /// 集群角色。
        /// - 0：master。
        /// - 1：slave。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Role")]
        public long? Role{ get; set; }

        /// <summary>
        /// 节点状态。
        /// - 0：readwrite,。
        /// - 1：read。
        /// - 2：backup。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public long? Status{ get; set; }

        /// <summary>
        /// 服务状态。
        /// 0-down。
        /// 1-on
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Connected")]
        public long? Connected{ get; set; }

        /// <summary>
        /// 节点创建时间。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateTime")]
        public string CreateTime{ get; set; }

        /// <summary>
        /// 节点下线时间。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DownTime")]
        public string DownTime{ get; set; }

        /// <summary>
        /// 节点 Slot 分布区间。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Slots")]
        public string Slots{ get; set; }

        /// <summary>
        /// 节点 Key分布。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Keys")]
        public long? Keys{ get; set; }

        /// <summary>
        /// 节点 QPS。分片节点每秒执行次数。单位：次/秒。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Qps")]
        public long? Qps{ get; set; }

        /// <summary>
        /// 节点 QPS 倾斜度。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("QpsSlope")]
        public float? QpsSlope{ get; set; }

        /// <summary>
        /// 节点存储。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Storage")]
        public long? Storage{ get; set; }

        /// <summary>
        /// 节点存储倾斜度。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StorageSlope")]
        public float? StorageSlope{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "RunId", this.RunId);
            this.SetParamSimple(map, prefix + "Role", this.Role);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "Connected", this.Connected);
            this.SetParamSimple(map, prefix + "CreateTime", this.CreateTime);
            this.SetParamSimple(map, prefix + "DownTime", this.DownTime);
            this.SetParamSimple(map, prefix + "Slots", this.Slots);
            this.SetParamSimple(map, prefix + "Keys", this.Keys);
            this.SetParamSimple(map, prefix + "Qps", this.Qps);
            this.SetParamSimple(map, prefix + "QpsSlope", this.QpsSlope);
            this.SetParamSimple(map, prefix + "Storage", this.Storage);
            this.SetParamSimple(map, prefix + "StorageSlope", this.StorageSlope);
        }
    }
}

