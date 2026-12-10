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

namespace TencentCloud.Cdc.V20201214.Models
{
    using System.Collections.Generic;

    public class DedicatedCluster : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 专用集群id。如"cluster-xxxxx"。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DedicatedClusterId")]
        public string DedicatedClusterId{ get; set; }

        /// <summary>
        /// 专用集群所属可用区名称。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Zone")]
        public string Zone{ get; set; }

        /// <summary>
        /// 专用集群的描述。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Description")]
        public string Description{ get; set; }

        /// <summary>
        /// 专用集群的名称。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// 专用集群的生命周期。如"PENDING"。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LifecycleStatus")]
        public string LifecycleStatus{ get; set; }

        /// <summary>
        /// 专用集群的创建时间。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateTime")]
        public string CreateTime{ get; set; }

        /// <summary>
        /// 专用集群所属的站点id。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SiteId")]
        public string SiteId{ get; set; }

        /// <summary>
        /// 专用集群的运营状态
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RunningStatus")]
        public string RunningStatus{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "DedicatedClusterId", this.DedicatedClusterId);
            this.SetParamSimple(map, prefix + "Zone", this.Zone);
            this.SetParamSimple(map, prefix + "Description", this.Description);
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "LifecycleStatus", this.LifecycleStatus);
            this.SetParamSimple(map, prefix + "CreateTime", this.CreateTime);
            this.SetParamSimple(map, prefix + "SiteId", this.SiteId);
            this.SetParamSimple(map, prefix + "RunningStatus", this.RunningStatus);
        }
    }
}

