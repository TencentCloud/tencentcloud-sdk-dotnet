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

namespace TencentCloud.Cfw.V20190904.Models
{
    using System.Collections.Generic;

    public class EdgeIpSwitch : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 公网IP
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PublicIp")]
        public string PublicIp{ get; set; }

        /// <summary>
        /// vpc 中第一个EIP开关打开，需要指定子网创建私有连接
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubnetId")]
        public string SubnetId{ get; set; }

        /// <summary>
        /// 创建私有连接指定IP
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EndpointIp")]
        public string EndpointIp{ get; set; }

        /// <summary>
        /// 0 : 旁路 1 : 串行
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SwitchMode")]
        public long? SwitchMode{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "PublicIp", this.PublicIp);
            this.SetParamSimple(map, prefix + "SubnetId", this.SubnetId);
            this.SetParamSimple(map, prefix + "EndpointIp", this.EndpointIp);
            this.SetParamSimple(map, prefix + "SwitchMode", this.SwitchMode);
        }
    }
}

