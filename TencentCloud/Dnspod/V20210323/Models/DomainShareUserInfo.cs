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

namespace TencentCloud.Dnspod.V20210323.Models
{
    using System.Collections.Generic;

    public class DomainShareUserInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 共享记录ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DomainShareId")]
        public ulong? DomainShareId{ get; set; }

        /// <summary>
        /// 共享模式。r-只读；rw-可读写。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Mode")]
        public string Mode{ get; set; }

        /// <summary>
        /// 共享到的用户昵称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Nickname")]
        public string Nickname{ get; set; }

        /// <summary>
        /// 共享到的用户UIN
        /// </summary>
        [Newtonsoft.Json.JsonProperty("QCloudUIN")]
        public string QCloudUIN{ get; set; }

        /// <summary>
        /// 共享状态。enabled-有效；pause-无效。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public string Status{ get; set; }

        /// <summary>
        /// 共享的子域名
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubDomain")]
        public string SubDomain{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "DomainShareId", this.DomainShareId);
            this.SetParamSimple(map, prefix + "Mode", this.Mode);
            this.SetParamSimple(map, prefix + "Nickname", this.Nickname);
            this.SetParamSimple(map, prefix + "QCloudUIN", this.QCloudUIN);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "SubDomain", this.SubDomain);
        }
    }
}

