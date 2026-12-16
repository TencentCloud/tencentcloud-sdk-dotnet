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

namespace TencentCloud.Cdb.V20170320.Models
{
    using System.Collections.Generic;

    public class AccountInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>账号备注信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Notes")]
        public string Notes{ get; set; }

        /// <summary>
        /// <p>账号的域名</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Host")]
        public string Host{ get; set; }

        /// <summary>
        /// <p>账号的名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("User")]
        public string User{ get; set; }

        /// <summary>
        /// <p>账号信息修改时间</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModifyTime")]
        public string ModifyTime{ get; set; }

        /// <summary>
        /// <p>修改密码的时间</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModifyPasswordTime")]
        public string ModifyPasswordTime{ get; set; }

        /// <summary>
        /// <p>该值已废弃</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateTime")]
        [System.Obsolete]
        public string CreateTime{ get; set; }

        /// <summary>
        /// <p>用户最大可用实例连接数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MaxUserConnections")]
        public long? MaxUserConnections{ get; set; }

        /// <summary>
        /// <p>用户账号是否开启了密码轮转</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OpenCam")]
        public bool? OpenCam{ get; set; }

        /// <summary>
        /// <p>账号锁定状态</p><p>枚举值：</p><ul><li>locked： 账号已锁定</li><li>normal： 账号正常</li><li>not_supported： 此实例的账号不支持锁定</li></ul><p>MySQL5.7版本及以上支持此功能</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AccountLockStatus")]
        public string AccountLockStatus{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Notes", this.Notes);
            this.SetParamSimple(map, prefix + "Host", this.Host);
            this.SetParamSimple(map, prefix + "User", this.User);
            this.SetParamSimple(map, prefix + "ModifyTime", this.ModifyTime);
            this.SetParamSimple(map, prefix + "ModifyPasswordTime", this.ModifyPasswordTime);
            this.SetParamSimple(map, prefix + "CreateTime", this.CreateTime);
            this.SetParamSimple(map, prefix + "MaxUserConnections", this.MaxUserConnections);
            this.SetParamSimple(map, prefix + "OpenCam", this.OpenCam);
            this.SetParamSimple(map, prefix + "AccountLockStatus", this.AccountLockStatus);
        }
    }
}

