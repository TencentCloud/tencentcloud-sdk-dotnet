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

    public class AlarmNotifyHistory : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>通知的唯一ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NotifyId")]
        public string NotifyId{ get; set; }

        /// <summary>
        /// <p>告警策略ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PolicyId")]
        public string PolicyId{ get; set; }

        /// <summary>
        /// <p>告警周期iD</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SessionId")]
        public string SessionId{ get; set; }

        /// <summary>
        /// <p>通知时间 unix秒级时间戳</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NotifyTime")]
        public long? NotifyTime{ get; set; }

        /// <summary>
        /// <p>触发时间 unix秒级时间戳</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TriggerTime")]
        public long? TriggerTime{ get; set; }

        /// <summary>
        /// <p>告警级别 None 非分级告警级别; Note 提示级别; Warn 严重级别; Serious 紧急级别</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TriggerLevel")]
        public string TriggerLevel{ get; set; }

        /// <summary>
        /// <p>告警内容</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AlarmContent")]
        public string AlarmContent{ get; set; }

        /// <summary>
        /// <p>告警对象</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AlarmObject")]
        public string AlarmObject{ get; set; }

        /// <summary>
        /// <p>本次告警通知涉及到的渠道合集</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ChannelSet")]
        public string[] ChannelSet{ get; set; }

        /// <summary>
        /// <p>渠道的接收人信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ChannelsReceivers")]
        public ChannelsReceivers[] ChannelsReceivers{ get; set; }

        /// <summary>
        /// <p>告警策略名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PolicyName")]
        public string PolicyName{ get; set; }

        /// <summary>
        /// <p>Prometheus实例ID, 仅当 MT_PROME 时有效</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PromeInstanceID")]
        public string PromeInstanceID{ get; set; }

        /// <summary>
        /// <p>Prometheus实例所在的地域, 仅当 MT_PROME 时有效</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PromeInstanceRegion")]
        public string PromeInstanceRegion{ get; set; }

        /// <summary>
        /// <p>通知模板相关的配置信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Notices")]
        public NotifyRelatedNotice[] Notices{ get; set; }

        /// <summary>
        /// <p>告警触发状态  Trigger 告警状态触发; Recovery 告警状态恢复</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TriggerStatus")]
        public string TriggerStatus{ get; set; }

        /// <summary>
        /// <p>与当前Prometheus通知历史相关控制台页面地址，仅当 MR_PROME 时有效</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PromeConsoleURL")]
        public string PromeConsoleURL{ get; set; }

        /// <summary>
        /// <p>告警的lable</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Labels")]
        public AlarmLable[] Labels{ get; set; }

        /// <summary>
        /// <p>该条通知实际执行的接收人/组明细。一条元素对应通知模板里的一条渠道发送规则</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ReceiverGroups")]
        public ReceiverGroup[] ReceiverGroups{ get; set; }

        /// <summary>
        /// <p>发送时的告警历史 ID，用于从通知历史跳到对应告警历史。非分级告警与告警 ID 相同；分级告警为“告警 ID_发生时间的 32 进制_告警级别”。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AlarmId")]
        public string AlarmId{ get; set; }

        /// <summary>
        /// <p>发送时的告警内容，不含产品名前缀，按请求语言返回。用于列表「告警历史」的展示文案。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AlarmName")]
        public string AlarmName{ get; set; }

        /// <summary>
        /// <p>发送时的告警状态。控制台「告警状态」请使用 TriggerStatus。无数据、失效通知不返回该字段。</p><p>枚举值：</p><ul><li>ALARM： 未恢复</li><li>OK： 已恢复</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AlarmStatus")]
        public string AlarmStatus{ get; set; }

        /// <summary>
        /// <p>通知类型，无数据、失效通知不返回该字段。</p><p>枚举值：</p><ul><li>Recovery： 恢复</li><li>FirstTrigger： 首次触发</li><li>ContinueTrigger： 持续触发</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NotifyType")]
        public string NotifyType{ get; set; }

        /// <summary>
        /// <p>1=存在或无法判定，0=按策略库查不到</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PolicyExists")]
        public long? PolicyExists{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "NotifyId", this.NotifyId);
            this.SetParamSimple(map, prefix + "PolicyId", this.PolicyId);
            this.SetParamSimple(map, prefix + "SessionId", this.SessionId);
            this.SetParamSimple(map, prefix + "NotifyTime", this.NotifyTime);
            this.SetParamSimple(map, prefix + "TriggerTime", this.TriggerTime);
            this.SetParamSimple(map, prefix + "TriggerLevel", this.TriggerLevel);
            this.SetParamSimple(map, prefix + "AlarmContent", this.AlarmContent);
            this.SetParamSimple(map, prefix + "AlarmObject", this.AlarmObject);
            this.SetParamArraySimple(map, prefix + "ChannelSet.", this.ChannelSet);
            this.SetParamArrayObj(map, prefix + "ChannelsReceivers.", this.ChannelsReceivers);
            this.SetParamSimple(map, prefix + "PolicyName", this.PolicyName);
            this.SetParamSimple(map, prefix + "PromeInstanceID", this.PromeInstanceID);
            this.SetParamSimple(map, prefix + "PromeInstanceRegion", this.PromeInstanceRegion);
            this.SetParamArrayObj(map, prefix + "Notices.", this.Notices);
            this.SetParamSimple(map, prefix + "TriggerStatus", this.TriggerStatus);
            this.SetParamSimple(map, prefix + "PromeConsoleURL", this.PromeConsoleURL);
            this.SetParamArrayObj(map, prefix + "Labels.", this.Labels);
            this.SetParamArrayObj(map, prefix + "ReceiverGroups.", this.ReceiverGroups);
            this.SetParamSimple(map, prefix + "AlarmId", this.AlarmId);
            this.SetParamSimple(map, prefix + "AlarmName", this.AlarmName);
            this.SetParamSimple(map, prefix + "AlarmStatus", this.AlarmStatus);
            this.SetParamSimple(map, prefix + "NotifyType", this.NotifyType);
            this.SetParamSimple(map, prefix + "PolicyExists", this.PolicyExists);
        }
    }
}

