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

namespace TencentCloud.Adp.V20260520.Models
{
    using System.Collections.Generic;

    public class AppTriggerWebhookConfig : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>触发器webhook参数配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ParamSchemaConfig")]
        public AppTriggerWebhookParamSchemaConfig ParamSchemaConfig{ get; set; }

        /// <summary>
        /// Webhook 来源扩展配置。通用 Webhook 不传；工蜂/TAPD 传对应配置及 OAuth 凭证，GongfengConfig 与 TAPDConfig 互斥且须与 WebhookProvider 一致。
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WebhookConfigExt")]
        public AppTriggerWebhookConfigExt WebhookConfigExt{ get; set; }

        /// <summary>
        /// <p>webhook的key</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WebhookKey")]
        public string WebhookKey{ get; set; }

        /// <summary>
        /// Webhook 来源。0：未指定，兼容通用 Webhook；1：工蜂；2：TAPD。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WebhookProvider")]
        public long? WebhookProvider{ get; set; }

        /// <summary>
        /// <p>webhook的密钥</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WebhookToken")]
        public string WebhookToken{ get; set; }

        /// <summary>
        /// <p>webhook的地址</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WebhookUrl")]
        public string WebhookUrl{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamObj(map, prefix + "ParamSchemaConfig.", this.ParamSchemaConfig);
            this.SetParamObj(map, prefix + "WebhookConfigExt.", this.WebhookConfigExt);
            this.SetParamSimple(map, prefix + "WebhookKey", this.WebhookKey);
            this.SetParamSimple(map, prefix + "WebhookProvider", this.WebhookProvider);
            this.SetParamSimple(map, prefix + "WebhookToken", this.WebhookToken);
            this.SetParamSimple(map, prefix + "WebhookUrl", this.WebhookUrl);
        }
    }
}

