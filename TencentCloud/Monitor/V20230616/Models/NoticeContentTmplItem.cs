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

namespace TencentCloud.Monitor.V20230616.Models
{
    using System.Collections.Generic;

    public class NoticeContentTmplItem : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>官网通知渠道配置</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("QCloudYehe")]
        public QCloudYeheNoticeTmplMatcher[] QCloudYehe{ get; set; }

        /// <summary>
        /// <p>企业微信机器人通知渠道配置</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WeWorkRobot")]
        public WeWorkRobotNoticeTmplMatcher[] WeWorkRobot{ get; set; }

        /// <summary>
        /// <p>钉钉机器人通知渠道配置</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DingDingRobot")]
        public DingDingRobotNoticeTmplMatcher[] DingDingRobot{ get; set; }

        /// <summary>
        /// <p>飞书机器人通知渠道配置</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FeiShuRobot")]
        public FeiShuRobotNoticeTmplMatcher[] FeiShuRobot{ get; set; }

        /// <summary>
        /// <p>自定义Webhook通知渠道配置</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Webhook")]
        public WebhookNoticeTmplMatcher[] Webhook{ get; set; }

        /// <summary>
        /// <p>Teams机器人通知渠道配置</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TeamsRobot")]
        public TeamsRobotNoticeTmplMatcher[] TeamsRobot{ get; set; }

        /// <summary>
        /// <p>PagerDutyRobot机器人通知渠道配置</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PagerDutyRobot")]
        public PagerDutyRobotNoticeTmplMatcher[] PagerDutyRobot{ get; set; }

        /// <summary>
        /// <p>GoogleChat</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GoogleChatRobot")]
        public GoogleChatRobotNoticeTmplMatcher[] GoogleChatRobot{ get; set; }

        /// <summary>
        /// <p>Slack</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SlackRobot")]
        public SlackRobotNoticeTmplMatcher[] SlackRobot{ get; set; }

        /// <summary>
        /// <p>Teams 工作流渠道</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TeamsWorkflowRobot")]
        public TeamsWorkflowRobotNoticeTmplMatcher[] TeamsWorkflowRobot{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamArrayObj(map, prefix + "QCloudYehe.", this.QCloudYehe);
            this.SetParamArrayObj(map, prefix + "WeWorkRobot.", this.WeWorkRobot);
            this.SetParamArrayObj(map, prefix + "DingDingRobot.", this.DingDingRobot);
            this.SetParamArrayObj(map, prefix + "FeiShuRobot.", this.FeiShuRobot);
            this.SetParamArrayObj(map, prefix + "Webhook.", this.Webhook);
            this.SetParamArrayObj(map, prefix + "TeamsRobot.", this.TeamsRobot);
            this.SetParamArrayObj(map, prefix + "PagerDutyRobot.", this.PagerDutyRobot);
            this.SetParamArrayObj(map, prefix + "GoogleChatRobot.", this.GoogleChatRobot);
            this.SetParamArrayObj(map, prefix + "SlackRobot.", this.SlackRobot);
            this.SetParamArrayObj(map, prefix + "TeamsWorkflowRobot.", this.TeamsWorkflowRobot);
        }
    }
}

