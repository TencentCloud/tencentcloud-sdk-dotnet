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

namespace TencentCloud.Cdwdoris.V20211228.Models
{
    using System.Collections.Generic;

    public class RestartClusterForNodeRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>集群ID，例如cdwch-xxxx</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceId")]
        public string InstanceId{ get; set; }

        /// <summary>
        /// <p>配置文件名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ConfigName")]
        public string ConfigName{ get; set; }

        /// <summary>
        /// <p>每次重启的批次</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BatchSize")]
        public long? BatchSize{ get; set; }

        /// <summary>
        /// <p>重启节点</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NodeList")]
        public string[] NodeList{ get; set; }

        /// <summary>
        /// <p>false表示非滚动重启，true表示滚动重启</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RollingRestart")]
        public bool? RollingRestart{ get; set; }

        /// <summary>
        /// <p>滚动重启摘流等待时间，支持60、120、180秒，默认60秒</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GracefulWaitingTime")]
        public long? GracefulWaitingTime{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "InstanceId", this.InstanceId);
            this.SetParamSimple(map, prefix + "ConfigName", this.ConfigName);
            this.SetParamSimple(map, prefix + "BatchSize", this.BatchSize);
            this.SetParamArraySimple(map, prefix + "NodeList.", this.NodeList);
            this.SetParamSimple(map, prefix + "RollingRestart", this.RollingRestart);
            this.SetParamSimple(map, prefix + "GracefulWaitingTime", this.GracefulWaitingTime);
        }
    }
}

