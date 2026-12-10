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

namespace TencentCloud.Cdwch.V20200915.Models
{
    using System.Collections.Generic;

    public class RestartInstanceRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 实例id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceId")]
        public string InstanceId{ get; set; }

        /// <summary>
        /// 节点类型，可选值：CK / ZK / CHPROXY
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NodeType")]
        public string NodeType{ get; set; }

        /// <summary>
        /// 符合节点类型的要重启的节点ip列表
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NodeIpList")]
        public string[] NodeIpList{ get; set; }

        /// <summary>
        /// 是否滚动重启，默认为true
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RollingRestart")]
        public bool? RollingRestart{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "InstanceId", this.InstanceId);
            this.SetParamSimple(map, prefix + "NodeType", this.NodeType);
            this.SetParamArraySimple(map, prefix + "NodeIpList.", this.NodeIpList);
            this.SetParamSimple(map, prefix + "RollingRestart", this.RollingRestart);
        }
    }
}

