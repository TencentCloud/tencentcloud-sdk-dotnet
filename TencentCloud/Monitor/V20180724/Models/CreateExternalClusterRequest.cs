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

namespace TencentCloud.Monitor.V20180724.Models
{
    using System.Collections.Generic;

    public class CreateExternalClusterRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 实例 ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceId")]
        public string InstanceId{ get; set; }

        /// <summary>
        /// 集群所在地域
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClusterRegion")]
        public string ClusterRegion{ get; set; }

        /// <summary>
        /// 集群名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClusterName")]
        public string ClusterName{ get; set; }

        /// <summary>
        /// 集群 ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClusterId")]
        public string ClusterId{ get; set; }

        /// <summary>
        /// 外部标签
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExternalLabels")]
        public Label[] ExternalLabels{ get; set; }

        /// <summary>
        /// 是否打开预聚合规则
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OpenDefaultRecord")]
        public bool? OpenDefaultRecord{ get; set; }

        /// <summary>
        /// 是否开启公网
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnableExternal")]
        public bool? EnableExternal{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "InstanceId", this.InstanceId);
            this.SetParamSimple(map, prefix + "ClusterRegion", this.ClusterRegion);
            this.SetParamSimple(map, prefix + "ClusterName", this.ClusterName);
            this.SetParamSimple(map, prefix + "ClusterId", this.ClusterId);
            this.SetParamArrayObj(map, prefix + "ExternalLabels.", this.ExternalLabels);
            this.SetParamSimple(map, prefix + "OpenDefaultRecord", this.OpenDefaultRecord);
            this.SetParamSimple(map, prefix + "EnableExternal", this.EnableExternal);
        }
    }
}

