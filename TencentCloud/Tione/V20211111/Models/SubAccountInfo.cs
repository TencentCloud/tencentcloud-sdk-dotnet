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

namespace TencentCloud.Tione.V20211111.Models
{
    using System.Collections.Generic;

    public class SubAccountInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 腾讯云主账号UIN
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Uin")]
        public string Uin{ get; set; }

        /// <summary>
        /// 腾讯云子账号UIN
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubUin")]
        public string SubUin{ get; set; }

        /// <summary>
        /// 子账号名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubUinName")]
        public string SubUinName{ get; set; }

        /// <summary>
        /// 子账号在Linux下的UID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LinuxUid")]
        public long? LinuxUid{ get; set; }

        /// <summary>
        /// 子账号在Linux下的GID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LinuxGid")]
        public long? LinuxGid{ get; set; }

        /// <summary>
        /// 子账号在Linux下的用户名
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LinuxUserName")]
        public string LinuxUserName{ get; set; }

        /// <summary>
        /// 是否开启 root 登录
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnableRootLogin")]
        public bool? EnableRootLogin{ get; set; }

        /// <summary>
        /// 更新时间
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpdateTime")]
        public string UpdateTime{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Uin", this.Uin);
            this.SetParamSimple(map, prefix + "SubUin", this.SubUin);
            this.SetParamSimple(map, prefix + "SubUinName", this.SubUinName);
            this.SetParamSimple(map, prefix + "LinuxUid", this.LinuxUid);
            this.SetParamSimple(map, prefix + "LinuxGid", this.LinuxGid);
            this.SetParamSimple(map, prefix + "LinuxUserName", this.LinuxUserName);
            this.SetParamSimple(map, prefix + "EnableRootLogin", this.EnableRootLogin);
            this.SetParamSimple(map, prefix + "UpdateTime", this.UpdateTime);
        }
    }
}

