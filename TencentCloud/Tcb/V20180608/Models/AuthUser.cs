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

namespace TencentCloud.Tcb.V20180608.Models
{
    using System.Collections.Generic;

    public class AuthUser : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>用户UUID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Id")]
        public string Id{ get; set; }

        /// <summary>
        /// <p>AUD</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AUD")]
        public string AUD{ get; set; }

        /// <summary>
        /// <p>角色，默认authenticated</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Role")]
        public string Role{ get; set; }

        /// <summary>
        /// <p>邮箱</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Email")]
        public string Email{ get; set; }

        /// <summary>
        /// <p>邮箱确认时间(RFC3339)(RFC3339, UTC+0, 格式 YYYY-MM-DDTHH:mm:ssZ)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EmailConfirmedAt")]
        public string EmailConfirmedAt{ get; set; }

        /// <summary>
        /// <p>手机号</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Phone")]
        public string Phone{ get; set; }

        /// <summary>
        /// <p>手机确认时间(RFC3339, UTC+0, 格式 YYYY-MM-DDTHH:mm:ssZ)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PhoneConfirmedAt")]
        public string PhoneConfirmedAt{ get; set; }

        /// <summary>
        /// <p>用户首次确认时间</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ConfirmedAt")]
        public string ConfirmedAt{ get; set; }

        /// <summary>
        /// <p>上次确认邮件发送时间(RFC3339, UTC+0, 格式 YYYY-MM-DDTHH:mm:ssZ)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ConfirmationSentAt")]
        public string ConfirmationSentAt{ get; set; }

        /// <summary>
        /// <p>上次恢复邮件发送时间(RFC3339, UTC+0, 格式 YYYY-MM-DDTHH:mm:ssZ)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RecoverySentAt")]
        public string RecoverySentAt{ get; set; }

        /// <summary>
        /// <p>上次邮箱变更邮件发送时间(RFC3339, UTC+0, 格式 YYYY-MM-DDTHH:mm:ssZ)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EmailChangeSentAt")]
        public string EmailChangeSentAt{ get; set; }

        /// <summary>
        /// <p>管理员维度metadata(用户不可改)。因云API不支持对象类型，此处传 JSON 字符串，如 {&quot;role&quot;:&quot;admin&quot;}</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AppMetadata")]
        public string AppMetadata{ get; set; }

        /// <summary>
        /// <p>用户自定义资料。因云API不支持对象类型，此处传 JSON 字符串，如 {&quot;username&quot;:&quot;alice&quot;}</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UserMetadata")]
        public string UserMetadata{ get; set; }

        /// <summary>
        /// <p>封禁截止时间(RFC3339, UTC+0, 格式 YYYY-MM-DDTHH:mm:ssZ)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BannedUntil")]
        public string BannedUntil{ get; set; }

        /// <summary>
        /// <p>是否匿名用户</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsAnonymous")]
        public bool? IsAnonymous{ get; set; }

        /// <summary>
        /// <p>是否SSO用户</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsSsoUser")]
        public bool? IsSsoUser{ get; set; }

        /// <summary>
        /// <p>创建时间(RFC3339, UTC+0, 格式 YYYY-MM-DDTHH:mm:ssZ)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreatedAt")]
        public string CreatedAt{ get; set; }

        /// <summary>
        /// <p>更新时间(RFC3339, UTC+0, 格式 YYYY-MM-DDTHH:mm:ssZ)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpdatedAt")]
        public string UpdatedAt{ get; set; }

        /// <summary>
        /// <p>最近登录时间(RFC3339, UTC+0, 格式 YYYY-MM-DDTHH:mm:ssZ)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LastSignInAt")]
        public string LastSignInAt{ get; set; }

        /// <summary>
        /// <p>软删除时间(RFC3339, UTC+0, 格式 YYYY-MM-DDTHH:mm:ssZ)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DeletedAt")]
        public string DeletedAt{ get; set; }

        /// <summary>
        /// <p>用户的身份（登录方式）列表，一个用户可绑定多个 identity。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Identities")]
        public AuthIdentity[] Identities{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Id", this.Id);
            this.SetParamSimple(map, prefix + "AUD", this.AUD);
            this.SetParamSimple(map, prefix + "Role", this.Role);
            this.SetParamSimple(map, prefix + "Email", this.Email);
            this.SetParamSimple(map, prefix + "EmailConfirmedAt", this.EmailConfirmedAt);
            this.SetParamSimple(map, prefix + "Phone", this.Phone);
            this.SetParamSimple(map, prefix + "PhoneConfirmedAt", this.PhoneConfirmedAt);
            this.SetParamSimple(map, prefix + "ConfirmedAt", this.ConfirmedAt);
            this.SetParamSimple(map, prefix + "ConfirmationSentAt", this.ConfirmationSentAt);
            this.SetParamSimple(map, prefix + "RecoverySentAt", this.RecoverySentAt);
            this.SetParamSimple(map, prefix + "EmailChangeSentAt", this.EmailChangeSentAt);
            this.SetParamSimple(map, prefix + "AppMetadata", this.AppMetadata);
            this.SetParamSimple(map, prefix + "UserMetadata", this.UserMetadata);
            this.SetParamSimple(map, prefix + "BannedUntil", this.BannedUntil);
            this.SetParamSimple(map, prefix + "IsAnonymous", this.IsAnonymous);
            this.SetParamSimple(map, prefix + "IsSsoUser", this.IsSsoUser);
            this.SetParamSimple(map, prefix + "CreatedAt", this.CreatedAt);
            this.SetParamSimple(map, prefix + "UpdatedAt", this.UpdatedAt);
            this.SetParamSimple(map, prefix + "LastSignInAt", this.LastSignInAt);
            this.SetParamSimple(map, prefix + "DeletedAt", this.DeletedAt);
            this.SetParamArrayObj(map, prefix + "Identities.", this.Identities);
        }
    }
}

