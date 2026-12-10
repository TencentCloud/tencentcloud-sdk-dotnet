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

namespace TencentCloud.Csip.V20221121.Models
{
    using System.Collections.Generic;

    public class MachineUser : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>首次采集时间（Unix时间戳）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FirstTime")]
        public long? FirstTime{ get; set; }

        /// <summary>
        /// <p>GID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Gid")]
        public string Gid{ get; set; }

        /// <summary>
        /// <p>Home目录</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HomePath")]
        public string HomePath{ get; set; }

        /// <summary>
        /// <p>是否域账号</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsDomain")]
        public long? IsDomain{ get; set; }

        /// <summary>
        /// <p>是否新增</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsNew")]
        public long? IsNew{ get; set; }

        /// <summary>
        /// <p>是否root</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsRoot")]
        public long? IsRoot{ get; set; }

        /// <summary>
        /// <p>是否允许SSH远程登录</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsSshLogin")]
        public long? IsSshLogin{ get; set; }

        /// <summary>
        /// <p>是否有sudo权限</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsSudo")]
        public long? IsSudo{ get; set; }

        /// <summary>
        /// <p>最近登录时间（Unix时间戳）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LastLoginTime")]
        public long? LastLoginTime{ get; set; }

        /// <summary>
        /// <p>登录方式</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LoginType")]
        public string LoginType{ get; set; }

        /// <summary>
        /// <p>主机基本信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MachineInfo")]
        public MachineBaseInfo MachineInfo{ get; set; }

        /// <summary>
        /// <p>名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// <p>密码修改时间</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PasswordChangeTime")]
        public string PasswordChangeTime{ get; set; }

        /// <summary>
        /// <p>密码到期时间</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PasswordDueTime")]
        public string PasswordDueTime{ get; set; }

        /// <summary>
        /// <p>密码锁定时间（天）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PasswordLockDays")]
        public long? PasswordLockDays{ get; set; }

        /// <summary>
        /// <p>密码状态</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PasswordStatus")]
        public long? PasswordStatus{ get; set; }

        /// <summary>
        /// <p>默认shell路径</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Shell")]
        public string Shell{ get; set; }

        /// <summary>
        /// <p>shell登录性</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ShellLoginStatus")]
        public long? ShellLoginStatus{ get; set; }

        /// <summary>
        /// <p>状态</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public string Status{ get; set; }

        /// <summary>
        /// <p>UID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Uid")]
        public string Uid{ get; set; }

        /// <summary>
        /// <p>数据更新时间（Unix时间戳）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpdateTime")]
        public long? UpdateTime{ get; set; }

        /// <summary>
        /// <p>账号类型，取值：0-访客，1-标准，2-管理员</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UserType")]
        public long? UserType{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "FirstTime", this.FirstTime);
            this.SetParamSimple(map, prefix + "Gid", this.Gid);
            this.SetParamSimple(map, prefix + "HomePath", this.HomePath);
            this.SetParamSimple(map, prefix + "IsDomain", this.IsDomain);
            this.SetParamSimple(map, prefix + "IsNew", this.IsNew);
            this.SetParamSimple(map, prefix + "IsRoot", this.IsRoot);
            this.SetParamSimple(map, prefix + "IsSshLogin", this.IsSshLogin);
            this.SetParamSimple(map, prefix + "IsSudo", this.IsSudo);
            this.SetParamSimple(map, prefix + "LastLoginTime", this.LastLoginTime);
            this.SetParamSimple(map, prefix + "LoginType", this.LoginType);
            this.SetParamObj(map, prefix + "MachineInfo.", this.MachineInfo);
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "PasswordChangeTime", this.PasswordChangeTime);
            this.SetParamSimple(map, prefix + "PasswordDueTime", this.PasswordDueTime);
            this.SetParamSimple(map, prefix + "PasswordLockDays", this.PasswordLockDays);
            this.SetParamSimple(map, prefix + "PasswordStatus", this.PasswordStatus);
            this.SetParamSimple(map, prefix + "Shell", this.Shell);
            this.SetParamSimple(map, prefix + "ShellLoginStatus", this.ShellLoginStatus);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "Uid", this.Uid);
            this.SetParamSimple(map, prefix + "UpdateTime", this.UpdateTime);
            this.SetParamSimple(map, prefix + "UserType", this.UserType);
        }
    }
}

