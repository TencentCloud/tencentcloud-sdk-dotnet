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

namespace TencentCloud.Dts.V20211206.Models
{
    using System.Collections.Generic;

    public class DescribeSubscribeDetailResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>数据订阅的ID，形如subs-b6x64o31tm</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubscribeId")]
        public string SubscribeId{ get; set; }

        /// <summary>
        /// <p>数据订阅实例的名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubscribeName")]
        public string SubscribeName{ get; set; }

        /// <summary>
        /// <p>订阅的数据库类型，目前支持 cynosdbmysql(tdsql-c mysql版),mariadb,mongodb,mysql,percona,tdpg(tdsql postgresql版),tdsqlpercona(tdsql mysql版)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Product")]
        public string Product{ get; set; }

        /// <summary>
        /// <p>订阅的云数据库实例ID，只有订阅云数据库该值才有意义</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceId")]
        public string InstanceId{ get; set; }

        /// <summary>
        /// <p>订阅的云数据库实例状态，只有订阅云数据库该值才有意义。可能值为：running, isolated, offline</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceStatus")]
        public string InstanceStatus{ get; set; }

        /// <summary>
        /// <p>订阅任务计费状态，可能值为：正常normal, 隔离中isolating, 已隔离isolated, 下线中offlining, 按量转包年包月中 post2PrePayIng</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public string Status{ get; set; }

        /// <summary>
        /// <p>订阅任务状态，可能值为：未启动notStarted, 校验中checking, 校验不通过checkNotPass, 校验通过checkPass, 启动中starting, 运行中running, 异常出错error</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubsStatus")]
        public string SubsStatus{ get; set; }

        /// <summary>
        /// <p>修改时间。当 <code>DateTimeISOFormat=true</code> 时返回 RFC 3339 格式（如 <code>2026-04-23T20:21:35+08:00</code>），否则返回 <code>Y-m-d h:m:s</code>（北京时间）。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModifyTime")]
        public string ModifyTime{ get; set; }

        /// <summary>
        /// <p>创建时间。当 <code>DateTimeISOFormat=true</code> 时返回 RFC 3339 格式（如 <code>2026-04-23T20:21:35+08:00</code>），否则返回 <code>Y-m-d h:m:s</code>（北京时间）。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateTime")]
        public string CreateTime{ get; set; }

        /// <summary>
        /// <p>隔离时间。当 <code>DateTimeISOFormat=true</code> 时返回 RFC 3339 格式（如 <code>2026-04-23T20:21:35+08:00</code>），否则返回 <code>Y-m-d h:m:s</code>（北京时间）。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsolateTime")]
        public string IsolateTime{ get; set; }

        /// <summary>
        /// <p>包年包月任务的到期时间。当 <code>DateTimeISOFormat=true</code> 时返回 RFC 3339 格式（如 <code>2026-04-23T20:21:35+08:00</code>），否则返回 <code>Y-m-d h:m:s</code>（北京时间）。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExpireTime")]
        public string ExpireTime{ get; set; }

        /// <summary>
        /// <p>下线时间。当 <code>DateTimeISOFormat=true</code> 时返回 RFC 3339 格式（如 <code>2026-04-23T20:21:35+08:00</code>），否则返回 <code>Y-m-d h:m:s</code>（北京时间）。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OfflineTime")]
        public string OfflineTime{ get; set; }

        /// <summary>
        /// <p>付费方式，可能值为：0-包年包月，1-按量计费</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PayType")]
        public long? PayType{ get; set; }

        /// <summary>
        /// <p>自动续费标识。只有当 PayType=0，该值才有意义。枚举值：0-不自动续费，1-自动续费</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AutoRenewFlag")]
        public long? AutoRenewFlag{ get; set; }

        /// <summary>
        /// <p>任务所在地域</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Region")]
        public string Region{ get; set; }

        /// <summary>
        /// <p>Kafka topic</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Topic")]
        public string Topic{ get; set; }

        /// <summary>
        /// <p>Kafka服务Broker地址</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Broker")]
        public string Broker{ get; set; }

        /// <summary>
        /// <p>数据订阅的类型，当 Product 不为 mongodb 时，可能值为：all-全实例更新；dml-数据更新；ddl-结构更新；dmlAndDdl-数据更新+结构更新。当 Product 为 mongodb 时，可能值为 all-全实例更新；database-订阅单库；collection-订阅单集合</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubscribeMode")]
        public string SubscribeMode{ get; set; }

        /// <summary>
        /// <p>订阅数据格式。如果为空则用的默认格式: mysql\cynosdbmysql\mariadb\percona\tdsqlpercona\tdpg是protobuf，mongo是json。当 DatabaseType 为 mysql和cynosdbmysql 时有三种可选协议：protobuf\avro\json。数据格式详情参考官网的消费demo文档</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Protocol")]
        public string Protocol{ get; set; }

        /// <summary>
        /// <p>订阅的数据库表信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubscribeObjects")]
        public SubscribeObject[] SubscribeObjects{ get; set; }

        /// <summary>
        /// <p>kafka配置信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("KafkaConfig")]
        public SubscribeKafkaConfig KafkaConfig{ get; set; }

        /// <summary>
        /// <p>订阅内置kafka的版本信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("KafkaVersion")]
        public string KafkaVersion{ get; set; }

        /// <summary>
        /// <p>源数据库接入类型，如：extranet(公网)、vpncloud(vpn接入)、dcg(专线接入)、ccn(云联网)、cdb(云数据库)、cvm(云服务器自建)、intranet(自研上云)、vpc(私有网络vpc)。注意具体可选值依赖当前链路支持能力</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AccessType")]
        public string AccessType{ get; set; }

        /// <summary>
        /// <p>接入类型信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Endpoints")]
        public EndpointItem[] Endpoints{ get; set; }

        /// <summary>
        /// <p>mongo输出聚合设置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PipelineInfo")]
        public PipelineInfo[] PipelineInfo{ get; set; }

        /// <summary>
        /// <p>标签</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Tags")]
        public TagItem[] Tags{ get; set; }

        /// <summary>
        /// <p>订阅任务报错信息</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Errors")]
        public SubsErr[] Errors{ get; set; }

        /// <summary>
        /// <p>为业务添加的额外信息。参数名作key，参数值作value。<br>mysql选填参数：ProcessXA-是否处理XA事务，为true处理，其他不处理。<br>mongo选填参数：SubscribeType-订阅类型，目前只支持changeStream。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExtraAttr")]
        public KeyValuePairOption[] ExtraAttr{ get; set; }

        /// <summary>
        /// <p>数据订阅版本, 当前支持kafka和kafkaPro（专业版）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubscribeVersion")]
        public string SubscribeVersion{ get; set; }

        /// <summary>
        /// <p>消费端地址所在vpc</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ConsumerVpcId")]
        public string ConsumerVpcId{ get; set; }

        /// <summary>
        /// <p>消费端地址所在子网</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ConsumerSubnetId")]
        public string ConsumerSubnetId{ get; set; }

        /// <summary>
        /// <p>订阅实例规格</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceClass")]
        public string InstanceClass{ get; set; }

        /// <summary>
        /// <p>源端实例的实际分片数，仅源端为TDSQL MySQL版且分片数大于1时返回</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SrcShardCount")]
        public ulong? SrcShardCount{ get; set; }

        /// <summary>
        /// <p>当前生效的计费分片数，返回条件同SrcShardCount</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BilledShardCount")]
        public ulong? BilledShardCount{ get; set; }

        /// <summary>
        /// <p>下一计费周期生效的分片数，仅与当前生效值不同时返回</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NextBilledShardCount")]
        public ulong? NextBilledShardCount{ get; set; }

        /// <summary>
        /// <p>下一计费周期分片数的生效时间。当 <code>DateTimeISOFormat=true</code> 时返回 RFC 3339 格式，否则返回 <code>yyyy-mm-dd hh:mm:ss</code>（北京时间）</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NextBilledShardTime")]
        public string NextBilledShardTime{ get; set; }

        /// <summary>
        /// <p>购买模式，仅待支付任务有意义。</p><p>枚举值：</p><ul><li>configFirst： 先配置后购买</li><li>buyFirst： 先购买后配置</li></ul>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PurchaseMode")]
        public string PurchaseMode{ get; set; }

        /// <summary>
        /// <p>待支付任务的自动释放时间，仅待支付任务返回。当 <code>DateTimeISOFormat=true</code> 时返回 RFC 3339 格式，否则返回 <code>yyyy-mm-dd hh:mm:ss</code>（北京时间）</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PendingPaymentExpireTime")]
        public string PendingPaymentExpireTime{ get; set; }

        /// <summary>
        /// <p>是否存在有效期内的未支付订单</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HasUnpaidOrder")]
        public bool? HasUnpaidOrder{ get; set; }

        /// <summary>
        /// <p>消费接入点安全组 ids</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ConsumerSecurityGroupIds")]
        public string[] ConsumerSecurityGroupIds{ get; set; }

        /// <summary>
        /// 唯一请求 ID，由服务端生成，每次请求都会返回（若请求因其他原因未能抵达服务端，则该次请求不会获得 RequestId）。定位问题时需要提供该次请求的 RequestId。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RequestId")]
        public string RequestId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "SubscribeId", this.SubscribeId);
            this.SetParamSimple(map, prefix + "SubscribeName", this.SubscribeName);
            this.SetParamSimple(map, prefix + "Product", this.Product);
            this.SetParamSimple(map, prefix + "InstanceId", this.InstanceId);
            this.SetParamSimple(map, prefix + "InstanceStatus", this.InstanceStatus);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "SubsStatus", this.SubsStatus);
            this.SetParamSimple(map, prefix + "ModifyTime", this.ModifyTime);
            this.SetParamSimple(map, prefix + "CreateTime", this.CreateTime);
            this.SetParamSimple(map, prefix + "IsolateTime", this.IsolateTime);
            this.SetParamSimple(map, prefix + "ExpireTime", this.ExpireTime);
            this.SetParamSimple(map, prefix + "OfflineTime", this.OfflineTime);
            this.SetParamSimple(map, prefix + "PayType", this.PayType);
            this.SetParamSimple(map, prefix + "AutoRenewFlag", this.AutoRenewFlag);
            this.SetParamSimple(map, prefix + "Region", this.Region);
            this.SetParamSimple(map, prefix + "Topic", this.Topic);
            this.SetParamSimple(map, prefix + "Broker", this.Broker);
            this.SetParamSimple(map, prefix + "SubscribeMode", this.SubscribeMode);
            this.SetParamSimple(map, prefix + "Protocol", this.Protocol);
            this.SetParamArrayObj(map, prefix + "SubscribeObjects.", this.SubscribeObjects);
            this.SetParamObj(map, prefix + "KafkaConfig.", this.KafkaConfig);
            this.SetParamSimple(map, prefix + "KafkaVersion", this.KafkaVersion);
            this.SetParamSimple(map, prefix + "AccessType", this.AccessType);
            this.SetParamArrayObj(map, prefix + "Endpoints.", this.Endpoints);
            this.SetParamArrayObj(map, prefix + "PipelineInfo.", this.PipelineInfo);
            this.SetParamArrayObj(map, prefix + "Tags.", this.Tags);
            this.SetParamArrayObj(map, prefix + "Errors.", this.Errors);
            this.SetParamArrayObj(map, prefix + "ExtraAttr.", this.ExtraAttr);
            this.SetParamSimple(map, prefix + "SubscribeVersion", this.SubscribeVersion);
            this.SetParamSimple(map, prefix + "ConsumerVpcId", this.ConsumerVpcId);
            this.SetParamSimple(map, prefix + "ConsumerSubnetId", this.ConsumerSubnetId);
            this.SetParamSimple(map, prefix + "InstanceClass", this.InstanceClass);
            this.SetParamSimple(map, prefix + "SrcShardCount", this.SrcShardCount);
            this.SetParamSimple(map, prefix + "BilledShardCount", this.BilledShardCount);
            this.SetParamSimple(map, prefix + "NextBilledShardCount", this.NextBilledShardCount);
            this.SetParamSimple(map, prefix + "NextBilledShardTime", this.NextBilledShardTime);
            this.SetParamSimple(map, prefix + "PurchaseMode", this.PurchaseMode);
            this.SetParamSimple(map, prefix + "PendingPaymentExpireTime", this.PendingPaymentExpireTime);
            this.SetParamSimple(map, prefix + "HasUnpaidOrder", this.HasUnpaidOrder);
            this.SetParamArraySimple(map, prefix + "ConsumerSecurityGroupIds.", this.ConsumerSecurityGroupIds);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

