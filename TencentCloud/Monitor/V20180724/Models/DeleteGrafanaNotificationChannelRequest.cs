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

    public class DeleteGrafanaNotificationChannelRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Grafana 实例 ID，例如：grafana-abcdefgh</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceId")]
        public string InstanceId{ get; set; }

        /// <summary>
        /// <p>通道 ID 数组</p><p>通过 DescribeGrafanaChannels 获取</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ChannelIDs")]
        [System.Obsolete]
        public string[] ChannelIDs{ get; set; }

        /// <summary>
        /// <p>通道 ID 数组</p><p>通过 DescribeGrafanaChannels 获取</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ChannelIds")]
        public string[] ChannelIds{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "InstanceId", this.InstanceId);
            this.SetParamArraySimple(map, prefix + "ChannelIDs.", this.ChannelIDs);
            this.SetParamArraySimple(map, prefix + "ChannelIds.", this.ChannelIds);
        }
    }
}

