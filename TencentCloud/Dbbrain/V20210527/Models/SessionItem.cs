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

namespace TencentCloud.Dbbrain.V20210527.Models
{
    using System.Collections.Generic;

    public class SessionItem : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>访问来源。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Ip")]
        public string Ip{ get; set; }

        /// <summary>
        /// <p>当前访问来源活跃连接数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ActiveConn")]
        public string ActiveConn{ get; set; }

        /// <summary>
        /// <p>当前访问来源总连接数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AllConn")]
        public long? AllConn{ get; set; }

        /// <summary>
        /// <p>是否为内网ip</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsInternalIp")]
        public bool? IsInternalIp{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Ip", this.Ip);
            this.SetParamSimple(map, prefix + "ActiveConn", this.ActiveConn);
            this.SetParamSimple(map, prefix + "AllConn", this.AllConn);
            this.SetParamSimple(map, prefix + "IsInternalIp", this.IsInternalIp);
        }
    }
}

