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

namespace TencentCloud.Ess.V20201111.Models
{
    using System.Collections.Generic;

    public class UserInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>用户在平台中的编号（UserId）</p><p>UserId 获取方式：<a href="https://qcloudimg.tencent-cloud.cn/raw/6b054d6161b04c24855de15cb243f6bf.png" target="_blank">点击查看</a></p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UserId")]
        public string UserId{ get; set; }

        /// <summary>
        /// <p>用户的来源渠道，一般不用传，特定场景根据接口说明传值</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Channel")]
        [System.Obsolete]
        public string Channel{ get; set; }

        /// <summary>
        /// <p>用户在渠道的编号，一般不用传，特定场景根据接口说明传值</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OpenId")]
        [System.Obsolete]
        public string OpenId{ get; set; }

        /// <summary>
        /// <p>用户真实IP，内部字段，暂未开放</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClientIp")]
        [System.Obsolete]
        public string ClientIp{ get; set; }

        /// <summary>
        /// <p>用户代理IP，内部字段，暂未开放</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProxyIp")]
        [System.Obsolete]
        public string ProxyIp{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "UserId", this.UserId);
            this.SetParamSimple(map, prefix + "Channel", this.Channel);
            this.SetParamSimple(map, prefix + "OpenId", this.OpenId);
            this.SetParamSimple(map, prefix + "ClientIp", this.ClientIp);
            this.SetParamSimple(map, prefix + "ProxyIp", this.ProxyIp);
        }
    }
}

