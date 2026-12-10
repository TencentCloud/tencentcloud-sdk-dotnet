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

    public class InstanceProxySlowlogDetail : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>慢查询耗时时长。单位：毫秒。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Duration")]
        public long? Duration{ get; set; }

        /// <summary>
        /// <p>客户端地址。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Client")]
        public string Client{ get; set; }

        /// <summary>
        /// <p>慢查询的命令。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Command")]
        public string Command{ get; set; }

        /// <summary>
        /// <p>慢查询详细命令行信息。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CommandLine")]
        public string CommandLine{ get; set; }

        /// <summary>
        /// <p>执行时间。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExecuteTime")]
        public string ExecuteTime{ get; set; }

        /// <summary>
        /// <p>收客户端请求时长(ms)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RecvClientEnd")]
        public long? RecvClientEnd{ get; set; }

        /// <summary>
        /// <p>发送客户端请求时长(ms)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SendClientEnd")]
        public long? SendClientEnd{ get; set; }

        /// <summary>
        /// <p>Proxy节点ID。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Node")]
        public string Node{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Duration", this.Duration);
            this.SetParamSimple(map, prefix + "Client", this.Client);
            this.SetParamSimple(map, prefix + "Command", this.Command);
            this.SetParamSimple(map, prefix + "CommandLine", this.CommandLine);
            this.SetParamSimple(map, prefix + "ExecuteTime", this.ExecuteTime);
            this.SetParamSimple(map, prefix + "RecvClientEnd", this.RecvClientEnd);
            this.SetParamSimple(map, prefix + "SendClientEnd", this.SendClientEnd);
            this.SetParamSimple(map, prefix + "Node", this.Node);
        }
    }
}

