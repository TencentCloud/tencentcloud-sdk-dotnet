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

namespace TencentCloud.Mqtt.V20240516.Models
{
    using System.Collections.Generic;

    public class MQTTInstanceItem : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 实例ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceId")]
        public string InstanceId{ get; set; }

        /// <summary>
        /// 实例名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceName")]
        public string InstanceName{ get; set; }

        /// <summary>
        /// 实例版本
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Version")]
        public string Version{ get; set; }

        /// <summary>
        /// 实例类型
        /// BASIC，基础版
        /// PRO，专业版
        /// PLATINUM，铂金版
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceType")]
        public string InstanceType{ get; set; }

        /// <summary>
        /// 实例状态，
        /// RUNNING, 运行中
        /// MAINTAINING，维护中
        /// ABNORMAL，异常
        /// OVERDUE，欠费
        /// CREATING，创建中
        /// MODIFYING，变配中
        /// CREATE_FAILURE，创建失败
        /// MODIFY_FAILURE，变配失败
        /// DELETING，删除中
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceStatus")]
        public string InstanceStatus{ get; set; }

        /// <summary>
        /// 实例主题数上限
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TopicNumLimit")]
        public long? TopicNumLimit{ get; set; }

        /// <summary>
        /// 备注信息
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Remark")]
        public string Remark{ get; set; }

        /// <summary>
        /// 主题数量
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TopicNum")]
        public long? TopicNum{ get; set; }

        /// <summary>
        /// 商品规格
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SkuCode")]
        public string SkuCode{ get; set; }

        /// <summary>
        /// 弹性TPS限流值
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TpsLimit")]
        public long? TpsLimit{ get; set; }

        /// <summary>
        /// 创建时间，毫秒级时间戳
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateTime")]
        public long? CreateTime{ get; set; }

        /// <summary>
        /// 单客户端最大订阅数量
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MaxSubscriptionPerClient")]
        public long? MaxSubscriptionPerClient{ get; set; }

        /// <summary>
        /// 客户端连接数上线
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClientNumLimit")]
        public long? ClientNumLimit{ get; set; }

        /// <summary>
        /// 是否自动续费。仅包年包月集群生效。
        /// 1:自动续费
        /// 0:非自动续费
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RenewFlag")]
        public long? RenewFlag{ get; set; }

        /// <summary>
        /// 计费模式， POSTPAID，按量计费 PREPAID，包年包月
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PayMode")]
        public string PayMode{ get; set; }

        /// <summary>
        /// 到期时间，毫秒级时间戳
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExpiryTime")]
        public long? ExpiryTime{ get; set; }

        /// <summary>
        /// 预销毁时间，毫秒级时间戳
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DestroyTime")]
        public long? DestroyTime{ get; set; }

        /// <summary>
        /// 授权规则条数限制
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AuthorizationPolicyLimit")]
        public long? AuthorizationPolicyLimit{ get; set; }

        /// <summary>
        /// 最大ca配额
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MaxCaNum")]
        public long? MaxCaNum{ get; set; }

        /// <summary>
        /// 最大订阅数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MaxSubscription")]
        public long? MaxSubscription{ get; set; }

        /// <summary>
        /// 共享订阅组数最大限制
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SharedSubscriptionGroupLimit")]
        public long? SharedSubscriptionGroupLimit{ get; set; }

        /// <summary>
        /// 单个共享订阅组TopicFilter数限制
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MaxTopicFilterPerSharedSubscriptionGroup")]
        [System.Obsolete]
        public long? MaxTopicFilterPerSharedSubscriptionGroup{ get; set; }

        /// <summary>
        /// 自动订阅规则条数限制
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AutoSubscriptionPolicyLimit")]
        public long? AutoSubscriptionPolicyLimit{ get; set; }

        /// <summary>
        /// 单条自动订阅规则TopicFilter数限制
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MaxTopicFilterPerAutoSubscriptionPolicy")]
        public long? MaxTopicFilterPerAutoSubscriptionPolicy{ get; set; }

        /// <summary>
        /// 集群删除保护开关
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DeleteProtect")]
        public bool? DeleteProtect{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "InstanceId", this.InstanceId);
            this.SetParamSimple(map, prefix + "InstanceName", this.InstanceName);
            this.SetParamSimple(map, prefix + "Version", this.Version);
            this.SetParamSimple(map, prefix + "InstanceType", this.InstanceType);
            this.SetParamSimple(map, prefix + "InstanceStatus", this.InstanceStatus);
            this.SetParamSimple(map, prefix + "TopicNumLimit", this.TopicNumLimit);
            this.SetParamSimple(map, prefix + "Remark", this.Remark);
            this.SetParamSimple(map, prefix + "TopicNum", this.TopicNum);
            this.SetParamSimple(map, prefix + "SkuCode", this.SkuCode);
            this.SetParamSimple(map, prefix + "TpsLimit", this.TpsLimit);
            this.SetParamSimple(map, prefix + "CreateTime", this.CreateTime);
            this.SetParamSimple(map, prefix + "MaxSubscriptionPerClient", this.MaxSubscriptionPerClient);
            this.SetParamSimple(map, prefix + "ClientNumLimit", this.ClientNumLimit);
            this.SetParamSimple(map, prefix + "RenewFlag", this.RenewFlag);
            this.SetParamSimple(map, prefix + "PayMode", this.PayMode);
            this.SetParamSimple(map, prefix + "ExpiryTime", this.ExpiryTime);
            this.SetParamSimple(map, prefix + "DestroyTime", this.DestroyTime);
            this.SetParamSimple(map, prefix + "AuthorizationPolicyLimit", this.AuthorizationPolicyLimit);
            this.SetParamSimple(map, prefix + "MaxCaNum", this.MaxCaNum);
            this.SetParamSimple(map, prefix + "MaxSubscription", this.MaxSubscription);
            this.SetParamSimple(map, prefix + "SharedSubscriptionGroupLimit", this.SharedSubscriptionGroupLimit);
            this.SetParamSimple(map, prefix + "MaxTopicFilterPerSharedSubscriptionGroup", this.MaxTopicFilterPerSharedSubscriptionGroup);
            this.SetParamSimple(map, prefix + "AutoSubscriptionPolicyLimit", this.AutoSubscriptionPolicyLimit);
            this.SetParamSimple(map, prefix + "MaxTopicFilterPerAutoSubscriptionPolicy", this.MaxTopicFilterPerAutoSubscriptionPolicy);
            this.SetParamSimple(map, prefix + "DeleteProtect", this.DeleteProtect);
        }
    }
}

