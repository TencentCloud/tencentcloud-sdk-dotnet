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

namespace TencentCloud.Makers.V20261113.Models
{
    using System.Collections.Generic;

    public class CreateEventSubscriptionsRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Makers 站点 ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ZoneId")]
        public string ZoneId{ get; set; }

        /// <summary>
        /// <p>订阅的事件类型列表，至少 1 个。取值：deployment.created（部署创建）、deployment.building（部署构建中）、deployment.succeeded（部署成功）、deployment.failed（部署失败）、deployment.promoted（部署发布）、project.created（项目创建）、project.deleted（项目删除）、project.updated（项目更新）、domain.added（域名添加）、domain.verified（域名验证通过）、domain.ssl.issued（域名证书签发）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EventTypes")]
        public string[] EventTypes{ get; set; }

        /// <summary>
        /// <p>通知方式。取值：webhook（Webhook 推送）、internal（站内信）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NotificationType")]
        public string NotificationType{ get; set; }

        /// <summary>
        /// <p>订阅的项目 ID 列表，单个 ID 长度 6~64。不传表示订阅站点下全部项目（含后续新建项目）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProjectIds")]
        public string[] ProjectIds{ get; set; }

        /// <summary>
        /// <p>Webhook 推送地址，必须以 http:// 或 https:// 开头，最长 500 个字符。NotificationType 为 webhook 时必填</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TargetUrl")]
        public string TargetUrl{ get; set; }

        /// <summary>
        /// <p>Webhook 鉴权 Token，长度 8~128，推送时携带供接收方校验来源。不传时自动生成并在出参中返回</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WebhookToken")]
        public string WebhookToken{ get; set; }

        /// <summary>
        /// <p>是否启用订阅，默认 true</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsActive")]
        public bool? IsActive{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ZoneId", this.ZoneId);
            this.SetParamArraySimple(map, prefix + "EventTypes.", this.EventTypes);
            this.SetParamSimple(map, prefix + "NotificationType", this.NotificationType);
            this.SetParamArraySimple(map, prefix + "ProjectIds.", this.ProjectIds);
            this.SetParamSimple(map, prefix + "TargetUrl", this.TargetUrl);
            this.SetParamSimple(map, prefix + "WebhookToken", this.WebhookToken);
            this.SetParamSimple(map, prefix + "IsActive", this.IsActive);
        }
    }
}

