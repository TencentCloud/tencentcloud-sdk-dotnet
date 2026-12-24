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

namespace TencentCloud.Es.V20180416.Models
{
    using System.Collections.Generic;

    public class InstanceInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>实例ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceId")]
        public string InstanceId{ get; set; }

        /// <summary>
        /// <p>实例名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceName")]
        public string InstanceName{ get; set; }

        /// <summary>
        /// <p>地域</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Region")]
        public string Region{ get; set; }

        /// <summary>
        /// <p>可用区</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Zone")]
        public string Zone{ get; set; }

        /// <summary>
        /// <p>用户ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AppId")]
        public ulong? AppId{ get; set; }

        /// <summary>
        /// <p>用户UIN</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Uin")]
        public string Uin{ get; set; }

        /// <summary>
        /// <p>实例所属VPC的UID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VpcUid")]
        public string VpcUid{ get; set; }

        /// <summary>
        /// <p>实例所属子网的UID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubnetUid")]
        public string SubnetUid{ get; set; }

        /// <summary>
        /// <p>实例状态，0:处理中,1:正常,-1:停止,-2:销毁中,-3:已销毁, -4:隔离中,2:创建集群时初始化中</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public long? Status{ get; set; }

        /// <summary>
        /// <p>自动续费标识。取值范围：<br>RENEW_FLAG_AUTO：自动续费<br>RENEW_FLAG_MANUAL：不自动续费<br>默认取值：<br>RENEW_FLAG_DEFAULT：不自动续费<br>若该参数指定为 RENEW_FLAG_AUTO，在账户余额充足的情况下，实例到期后将按月自动续费。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RenewFlag")]
        public string RenewFlag{ get; set; }

        /// <summary>
        /// <p>实例计费模式。取值范围：  PREPAID：表示预付费，即包年包月  POSTPAID_BY_HOUR：表示后付费，即按量计费  CDHPAID：CDH付费，即只对CDH计费，不对CDH上的实例计费。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ChargeType")]
        public string ChargeType{ get; set; }

        /// <summary>
        /// <p>包年包月购买时长,单位:月</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ChargePeriod")]
        public ulong? ChargePeriod{ get; set; }

        /// <summary>
        /// <p>节点规格<li>ES.S1.SMALL2：1核2G</li><li>ES.S1.MEDIUM4：2核4G</li><li>ES.S1.MEDIUM8：2核8G</li><li>ES.S1.LARGE16：4核16G</li><li>ES.S1.2XLARGE32：8核32G</li><li>ES.S1.4XLARGE32：16核32G</li><li>ES.S1.4XLARGE64：16核64G</li></p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NodeType")]
        public string NodeType{ get; set; }

        /// <summary>
        /// <p>节点个数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NodeNum")]
        public ulong? NodeNum{ get; set; }

        /// <summary>
        /// <p>节点CPU核数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CpuNum")]
        public ulong? CpuNum{ get; set; }

        /// <summary>
        /// <p>节点内存大小，单位GB</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MemSize")]
        public ulong? MemSize{ get; set; }

        /// <summary>
        /// <p>节点磁盘类型</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DiskType")]
        public string DiskType{ get; set; }

        /// <summary>
        /// <p>节点磁盘大小，单位GB</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DiskSize")]
        public ulong? DiskSize{ get; set; }

        /// <summary>
        /// <p>ES域名</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EsDomain")]
        public string EsDomain{ get; set; }

        /// <summary>
        /// <p>ES VIP</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EsVip")]
        public string EsVip{ get; set; }

        /// <summary>
        /// <p>ES端口</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EsPort")]
        public ulong? EsPort{ get; set; }

        /// <summary>
        /// <p>Kibana访问url</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("KibanaUrl")]
        public string KibanaUrl{ get; set; }

        /// <summary>
        /// <p>ES版本号</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EsVersion")]
        public string EsVersion{ get; set; }

        /// <summary>
        /// <p>ES配置项</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EsConfig")]
        public string EsConfig{ get; set; }

        /// <summary>
        /// <p>Kibana访问控制配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EsAcl")]
        public EsAcl EsAcl{ get; set; }

        /// <summary>
        /// <p>实例创建时间</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateTime")]
        public string CreateTime{ get; set; }

        /// <summary>
        /// <p>实例最后修改操作时间</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpdateTime")]
        public string UpdateTime{ get; set; }

        /// <summary>
        /// <p>实例到期时间</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Deadline")]
        public string Deadline{ get; set; }

        /// <summary>
        /// <p>实例类型（实例类型标识，当前只有1,2两种）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceType")]
        public ulong? InstanceType{ get; set; }

        /// <summary>
        /// <p>Ik分词器配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IkConfig")]
        public EsDictionaryInfo IkConfig{ get; set; }

        /// <summary>
        /// <p>专用主节点配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MasterNodeInfo")]
        public MasterNodeInfo MasterNodeInfo{ get; set; }

        /// <summary>
        /// <p>cos自动备份配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CosBackup")]
        public CosBackup CosBackup{ get; set; }

        /// <summary>
        /// <p>是否允许cos自动备份</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AllowCosBackup")]
        public bool? AllowCosBackup{ get; set; }

        /// <summary>
        /// <p>实例拥有的标签列表</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TagList")]
        public TagInfo[] TagList{ get; set; }

        /// <summary>
        /// <p>License类型<li>oss：开源版</li><li>basic：基础版</li><li>platinum：白金版</li>默认值platinum</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LicenseType")]
        public string LicenseType{ get; set; }

        /// <summary>
        /// <p>License类型<li>oss：开源版</li><li>basic：基础版</li><li>platinum：白金版</li><li>enterprise：企业版</li>默认值platinum</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RealLicenseType")]
        public string RealLicenseType{ get; set; }

        /// <summary>
        /// <p>是否为冷热集群<li>true: 冷热集群</li><li>false: 非冷热集群</li></p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnableHotWarmMode")]
        public bool? EnableHotWarmMode{ get; set; }

        /// <summary>
        /// <p>温节点规格<li>ES.S1.SMALL2：1核2G</li><li>ES.S1.MEDIUM4：2核4G</li><li>ES.S1.MEDIUM8：2核8G</li><li>ES.S1.LARGE16：4核16G</li><li>ES.S1.2XLARGE32：8核32G</li><li>ES.S1.4XLARGE32：16核32G</li><li>ES.S1.4XLARGE64：16核64G</li></p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WarmNodeType")]
        public string WarmNodeType{ get; set; }

        /// <summary>
        /// <p>温节点个数</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WarmNodeNum")]
        public ulong? WarmNodeNum{ get; set; }

        /// <summary>
        /// <p>温节点CPU核数</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WarmCpuNum")]
        public ulong? WarmCpuNum{ get; set; }

        /// <summary>
        /// <p>温节点内存内存大小，单位GB</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WarmMemSize")]
        public ulong? WarmMemSize{ get; set; }

        /// <summary>
        /// <p>温节点磁盘类型</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WarmDiskType")]
        public string WarmDiskType{ get; set; }

        /// <summary>
        /// <p>温节点磁盘大小，单位GB</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WarmDiskSize")]
        public ulong? WarmDiskSize{ get; set; }

        /// <summary>
        /// <p>集群节点信息列表</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NodeInfoList")]
        public NodeInfo[] NodeInfoList{ get; set; }

        /// <summary>
        /// <p>Es公网地址</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EsPublicUrl")]
        public string EsPublicUrl{ get; set; }

        /// <summary>
        /// <p>多可用区网络信息</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MultiZoneInfo")]
        public ZoneDetail[] MultiZoneInfo{ get; set; }

        /// <summary>
        /// <p>部署模式<li>0：单可用区</li><li>1：多可用区，北京、上海、上海金融、广州、南京、香港、新加坡、法兰克福（白名单控制）</li></p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DeployMode")]
        public ulong? DeployMode{ get; set; }

        /// <summary>
        /// <p>ES公网访问状态<li>OPEN：开启</li><li>CLOSE：关闭</li></p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PublicAccess")]
        public string PublicAccess{ get; set; }

        /// <summary>
        /// <p>ES公网访问控制配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EsPublicAcl")]
        public EsAcl EsPublicAcl{ get; set; }

        /// <summary>
        /// <p>Kibana内网地址</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("KibanaPrivateUrl")]
        public string KibanaPrivateUrl{ get; set; }

        /// <summary>
        /// <p>Kibana公网访问状态<li>OPEN：开启</li><li>CLOSE：关闭</li></p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("KibanaPublicAccess")]
        public string KibanaPublicAccess{ get; set; }

        /// <summary>
        /// <p>Kibana内网访问状态<li>OPEN：开启</li><li>CLOSE：关闭</li></p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("KibanaPrivateAccess")]
        public string KibanaPrivateAccess{ get; set; }

        /// <summary>
        /// <p>6.8（及以上版本）基础版是否开启xpack security认证<li>1：不开启</li><li>2：开启</li></p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SecurityType")]
        public ulong? SecurityType{ get; set; }

        /// <summary>
        /// <p>场景化模板类型：0、不开启；1、通用场景；2、日志场景；3、搜索场景</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SceneType")]
        public long? SceneType{ get; set; }

        /// <summary>
        /// <p>Kibana配置项</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("KibanaConfig")]
        public string KibanaConfig{ get; set; }

        /// <summary>
        /// <p>Kibana节点信息</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("KibanaNodeInfo")]
        public KibanaNodeInfo KibanaNodeInfo{ get; set; }

        /// <summary>
        /// <p>可视化节点配置</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WebNodeTypeInfo")]
        public WebNodeTypeInfo WebNodeTypeInfo{ get; set; }

        /// <summary>
        /// <p>JDK类型，oracle或kona</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Jdk")]
        public string Jdk{ get; set; }

        /// <summary>
        /// <p>集群网络通讯协议</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Protocol")]
        public string Protocol{ get; set; }

        /// <summary>
        /// <p>安全组id</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SecurityGroups")]
        public string[] SecurityGroups{ get; set; }

        /// <summary>
        /// <p>冷节点规格<li>ES.S1.SMALL2：1核2G</li><li>ES.S1.MEDIUM4：2核4G</li><li>ES.S1.MEDIUM8：2核8G</li><li>ES.S1.LARGE16：4核16G</li><li>ES.S1.2XLARGE32：8核32G</li><li>ES.S1.4XLARGE32：16核32G</li><li>ES.S1.4XLARGE64：16核64G</li></p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ColdNodeType")]
        public string ColdNodeType{ get; set; }

        /// <summary>
        /// <p>冷节点个数</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ColdNodeNum")]
        public ulong? ColdNodeNum{ get; set; }

        /// <summary>
        /// <p>冷节点CPU核数</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ColdCpuNum")]
        public ulong? ColdCpuNum{ get; set; }

        /// <summary>
        /// <p>冷节点内存大小，单位GB</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ColdMemSize")]
        public ulong? ColdMemSize{ get; set; }

        /// <summary>
        /// <p>冷节点磁盘类型</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ColdDiskType")]
        public string ColdDiskType{ get; set; }

        /// <summary>
        /// <p>冷节点磁盘大小，单位GB</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ColdDiskSize")]
        public ulong? ColdDiskSize{ get; set; }

        /// <summary>
        /// <p>冻节点规格<li>ES.S1.SMALL2：1核2G</li><li>ES.S1.MEDIUM4：2核4G</li><li>ES.S1.MEDIUM8：2核8G</li><li>ES.S1.LARGE16：4核16G</li><li>ES.S1.2XLARGE32：8核32G</li><li>ES.S1.4XLARGE32：16核32G</li><li>ES.S1.4XLARGE64：16核64G</li></p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FrozenNodeType")]
        public string FrozenNodeType{ get; set; }

        /// <summary>
        /// <p>冻节点个数</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FrozenNodeNum")]
        public ulong? FrozenNodeNum{ get; set; }

        /// <summary>
        /// <p>冻节点CPU核数</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FrozenCpuNum")]
        public ulong? FrozenCpuNum{ get; set; }

        /// <summary>
        /// <p>冻节点内存大小，单位GB</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FrozenMemSize")]
        public ulong? FrozenMemSize{ get; set; }

        /// <summary>
        /// <p>冻节点磁盘类型</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FrozenDiskType")]
        public string FrozenDiskType{ get; set; }

        /// <summary>
        /// <p>冻节点磁盘大小，单位GB</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FrozenDiskSize")]
        public ulong? FrozenDiskSize{ get; set; }

        /// <summary>
        /// <p>集群健康状态 -1 未知；0 Green; 1 Yellow; 2 Red</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HealthStatus")]
        public long? HealthStatus{ get; set; }

        /// <summary>
        /// <p>https集群内网url</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EsPrivateUrl")]
        public string EsPrivateUrl{ get; set; }

        /// <summary>
        /// <p>https集群内网域名</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EsPrivateDomain")]
        public string EsPrivateDomain{ get; set; }

        /// <summary>
        /// <p>集群的配置组信息</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EsConfigSets")]
        public EsConfigSetInfo[] EsConfigSets{ get; set; }

        /// <summary>
        /// <p>集群可维护时间段</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OperationDuration")]
        public OperationDuration OperationDuration{ get; set; }

        /// <summary>
        /// <p>web节点列表</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OptionalWebServiceInfos")]
        public OptionalWebServiceInfo[] OptionalWebServiceInfos{ get; set; }

        /// <summary>
        /// <p>自治索引开关</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AutoIndexEnabled")]
        public bool? AutoIndexEnabled{ get; set; }

        /// <summary>
        /// <p>是否支持存储计算分离</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnableHybridStorage")]
        public bool? EnableHybridStorage{ get; set; }

        /// <summary>
        /// <p>流程进度</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProcessPercent")]
        public float? ProcessPercent{ get; set; }

        /// <summary>
        /// <p>Kibana的alerting外网告警策略<li>OPEN：开启</li><li>CLOSE：关闭</li></p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("KibanaAlteringPublicAccess")]
        public string KibanaAlteringPublicAccess{ get; set; }

        /// <summary>
        /// <p>本月是否有内核可以更新：false-无，true-有</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HasKernelUpgrade")]
        public bool? HasKernelUpgrade{ get; set; }

        /// <summary>
        /// <p>cdcId，使用cdc子网时传递</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CdcId")]
        public string CdcId{ get; set; }

        /// <summary>
        /// <p>kibana内网vip</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("KibanaPrivateVip")]
        public string KibanaPrivateVip{ get; set; }

        /// <summary>
        /// <p>自定义kibana内网url</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CustomKibanaPrivateUrl")]
        public string CustomKibanaPrivateUrl{ get; set; }

        /// <summary>
        /// <p>节点出站访问详细信息</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OutboundPublicAcls")]
        public OutboundPublicAcl[] OutboundPublicAcls{ get; set; }

        /// <summary>
        /// <p>网络连接方案</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NetConnectScheme")]
        public string NetConnectScheme{ get; set; }

        /// <summary>
        /// <p>置放群组相关参数</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DisasterRecoverGroupAffinity")]
        public ulong? DisasterRecoverGroupAffinity{ get; set; }

        /// <summary>
        /// <p>子产品ID枚举值： 开源版：&quot;sp_es_io2&quot;， 基础版：&quot;sp_es_basic&quot;，白金版：&quot;sp_es_platinum&quot;，AI搜索增强版：&quot;sp_es_aisearch&quot;，企业版：&quot;sp_es_enterprise&quot;，CDC白金版：&quot;sp_es_cdc_platinum&quot;，日志增强版：&quot;sp_es_enlogging&quot;，tsearch：&quot;sp_tsearch_io2&quot;，logstash：&quot;sp_es_logstash&quot; ，可以为空，为空的时候后台取LicenseType映射该字段</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubProductCode")]
        public string SubProductCode{ get; set; }

        /// <summary>
        /// <p>存算分离cos用量，单位M</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CosBucketStorageSize")]
        public ulong? CosBucketStorageSize{ get; set; }

        /// <summary>
        /// <p>读写分离模式：0-不开启，1-本地读写分离，2-远端读写分离</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ReadWriteMode")]
        public long? ReadWriteMode{ get; set; }

        /// <summary>
        /// <p>是否有置放群组异步调度任务</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnableScheduleRecoverGroup")]
        public bool? EnableScheduleRecoverGroup{ get; set; }

        /// <summary>
        /// <p>异步调度任务的时间</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnableScheduleOperationDuration")]
        public EnableScheduleOperationDuration EnableScheduleOperationDuration{ get; set; }

        /// <summary>
        /// <p>开启集群保护：OPEN-开启，CLOSE-关闭</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnableDestroyProtection")]
        public string EnableDestroyProtection{ get; set; }

        /// <summary>
        /// <p>kibana内网访问地址</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ShowKibanaIpPort")]
        public string ShowKibanaIpPort{ get; set; }

        /// <summary>
        /// <p>是否为CDZLite可用区</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsCdzLite")]
        public bool? IsCdzLite{ get; set; }

        /// <summary>
        /// <p>集群内网tcp地址</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EsPrivateTcpUrl")]
        public string EsPrivateTcpUrl{ get; set; }

        /// <summary>
        /// <p>是否在回收站内</p><p>默认值：false</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsInRecycleBin")]
        public bool? IsInRecycleBin{ get; set; }

        /// <summary>
        /// <p>回收站内是否锁定</p><p>默认值：false</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RecycleLockEnabled")]
        public bool? RecycleLockEnabled{ get; set; }

        /// <summary>
        /// <p>预计销毁的时间</p><p>参数格式：YYYY-MM-DD hh:mm:ss</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MayDestroyPoint")]
        public string MayDestroyPoint{ get; set; }

        /// <summary>
        /// <p>延迟销毁的时间</p><p>单位：天</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DelayDestroyInterval")]
        public long? DelayDestroyInterval{ get; set; }

        /// <summary>
        /// <p>开启异常节点自动替换，0关闭，1开启</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnableAutoReplace")]
        public long? EnableAutoReplace{ get; set; }

        /// <summary>
        /// <p>开启mtls，0关闭，1开启</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OpenMTLS")]
        public ulong? OpenMTLS{ get; set; }

        /// <summary>
        /// <p>证书类型</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ServerCertSource")]
        public string ServerCertSource{ get; set; }

        /// <summary>
        /// <p>集群待迁移的VIP</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OldEsVip")]
        public string OldEsVip{ get; set; }

        /// <summary>
        /// <p>集群待迁移的TCP地址</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OldEsPrivateTcpUrl")]
        public string OldEsPrivateTcpUrl{ get; set; }

        /// <summary>
        /// <p>是否需要从VIP下线旧节点</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NeedOfflineOldNodesNotify")]
        public bool? NeedOfflineOldNodesNotify{ get; set; }

        /// <summary>
        /// <p>0 未开启 / 1 已开启 / 2 切换中</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LvmStatus")]
        public long? LvmStatus{ get; set; }

        /// <summary>
        /// <p>仅 LvmStatus=2 时返回，值为流程id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LvmSwitchFlowId")]
        public long? LvmSwitchFlowId{ get; set; }

        /// <summary>
        /// <p>TLS版本</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TlsVersion")]
        public string TlsVersion{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "InstanceId", this.InstanceId);
            this.SetParamSimple(map, prefix + "InstanceName", this.InstanceName);
            this.SetParamSimple(map, prefix + "Region", this.Region);
            this.SetParamSimple(map, prefix + "Zone", this.Zone);
            this.SetParamSimple(map, prefix + "AppId", this.AppId);
            this.SetParamSimple(map, prefix + "Uin", this.Uin);
            this.SetParamSimple(map, prefix + "VpcUid", this.VpcUid);
            this.SetParamSimple(map, prefix + "SubnetUid", this.SubnetUid);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "RenewFlag", this.RenewFlag);
            this.SetParamSimple(map, prefix + "ChargeType", this.ChargeType);
            this.SetParamSimple(map, prefix + "ChargePeriod", this.ChargePeriod);
            this.SetParamSimple(map, prefix + "NodeType", this.NodeType);
            this.SetParamSimple(map, prefix + "NodeNum", this.NodeNum);
            this.SetParamSimple(map, prefix + "CpuNum", this.CpuNum);
            this.SetParamSimple(map, prefix + "MemSize", this.MemSize);
            this.SetParamSimple(map, prefix + "DiskType", this.DiskType);
            this.SetParamSimple(map, prefix + "DiskSize", this.DiskSize);
            this.SetParamSimple(map, prefix + "EsDomain", this.EsDomain);
            this.SetParamSimple(map, prefix + "EsVip", this.EsVip);
            this.SetParamSimple(map, prefix + "EsPort", this.EsPort);
            this.SetParamSimple(map, prefix + "KibanaUrl", this.KibanaUrl);
            this.SetParamSimple(map, prefix + "EsVersion", this.EsVersion);
            this.SetParamSimple(map, prefix + "EsConfig", this.EsConfig);
            this.SetParamObj(map, prefix + "EsAcl.", this.EsAcl);
            this.SetParamSimple(map, prefix + "CreateTime", this.CreateTime);
            this.SetParamSimple(map, prefix + "UpdateTime", this.UpdateTime);
            this.SetParamSimple(map, prefix + "Deadline", this.Deadline);
            this.SetParamSimple(map, prefix + "InstanceType", this.InstanceType);
            this.SetParamObj(map, prefix + "IkConfig.", this.IkConfig);
            this.SetParamObj(map, prefix + "MasterNodeInfo.", this.MasterNodeInfo);
            this.SetParamObj(map, prefix + "CosBackup.", this.CosBackup);
            this.SetParamSimple(map, prefix + "AllowCosBackup", this.AllowCosBackup);
            this.SetParamArrayObj(map, prefix + "TagList.", this.TagList);
            this.SetParamSimple(map, prefix + "LicenseType", this.LicenseType);
            this.SetParamSimple(map, prefix + "RealLicenseType", this.RealLicenseType);
            this.SetParamSimple(map, prefix + "EnableHotWarmMode", this.EnableHotWarmMode);
            this.SetParamSimple(map, prefix + "WarmNodeType", this.WarmNodeType);
            this.SetParamSimple(map, prefix + "WarmNodeNum", this.WarmNodeNum);
            this.SetParamSimple(map, prefix + "WarmCpuNum", this.WarmCpuNum);
            this.SetParamSimple(map, prefix + "WarmMemSize", this.WarmMemSize);
            this.SetParamSimple(map, prefix + "WarmDiskType", this.WarmDiskType);
            this.SetParamSimple(map, prefix + "WarmDiskSize", this.WarmDiskSize);
            this.SetParamArrayObj(map, prefix + "NodeInfoList.", this.NodeInfoList);
            this.SetParamSimple(map, prefix + "EsPublicUrl", this.EsPublicUrl);
            this.SetParamArrayObj(map, prefix + "MultiZoneInfo.", this.MultiZoneInfo);
            this.SetParamSimple(map, prefix + "DeployMode", this.DeployMode);
            this.SetParamSimple(map, prefix + "PublicAccess", this.PublicAccess);
            this.SetParamObj(map, prefix + "EsPublicAcl.", this.EsPublicAcl);
            this.SetParamSimple(map, prefix + "KibanaPrivateUrl", this.KibanaPrivateUrl);
            this.SetParamSimple(map, prefix + "KibanaPublicAccess", this.KibanaPublicAccess);
            this.SetParamSimple(map, prefix + "KibanaPrivateAccess", this.KibanaPrivateAccess);
            this.SetParamSimple(map, prefix + "SecurityType", this.SecurityType);
            this.SetParamSimple(map, prefix + "SceneType", this.SceneType);
            this.SetParamSimple(map, prefix + "KibanaConfig", this.KibanaConfig);
            this.SetParamObj(map, prefix + "KibanaNodeInfo.", this.KibanaNodeInfo);
            this.SetParamObj(map, prefix + "WebNodeTypeInfo.", this.WebNodeTypeInfo);
            this.SetParamSimple(map, prefix + "Jdk", this.Jdk);
            this.SetParamSimple(map, prefix + "Protocol", this.Protocol);
            this.SetParamArraySimple(map, prefix + "SecurityGroups.", this.SecurityGroups);
            this.SetParamSimple(map, prefix + "ColdNodeType", this.ColdNodeType);
            this.SetParamSimple(map, prefix + "ColdNodeNum", this.ColdNodeNum);
            this.SetParamSimple(map, prefix + "ColdCpuNum", this.ColdCpuNum);
            this.SetParamSimple(map, prefix + "ColdMemSize", this.ColdMemSize);
            this.SetParamSimple(map, prefix + "ColdDiskType", this.ColdDiskType);
            this.SetParamSimple(map, prefix + "ColdDiskSize", this.ColdDiskSize);
            this.SetParamSimple(map, prefix + "FrozenNodeType", this.FrozenNodeType);
            this.SetParamSimple(map, prefix + "FrozenNodeNum", this.FrozenNodeNum);
            this.SetParamSimple(map, prefix + "FrozenCpuNum", this.FrozenCpuNum);
            this.SetParamSimple(map, prefix + "FrozenMemSize", this.FrozenMemSize);
            this.SetParamSimple(map, prefix + "FrozenDiskType", this.FrozenDiskType);
            this.SetParamSimple(map, prefix + "FrozenDiskSize", this.FrozenDiskSize);
            this.SetParamSimple(map, prefix + "HealthStatus", this.HealthStatus);
            this.SetParamSimple(map, prefix + "EsPrivateUrl", this.EsPrivateUrl);
            this.SetParamSimple(map, prefix + "EsPrivateDomain", this.EsPrivateDomain);
            this.SetParamArrayObj(map, prefix + "EsConfigSets.", this.EsConfigSets);
            this.SetParamObj(map, prefix + "OperationDuration.", this.OperationDuration);
            this.SetParamArrayObj(map, prefix + "OptionalWebServiceInfos.", this.OptionalWebServiceInfos);
            this.SetParamSimple(map, prefix + "AutoIndexEnabled", this.AutoIndexEnabled);
            this.SetParamSimple(map, prefix + "EnableHybridStorage", this.EnableHybridStorage);
            this.SetParamSimple(map, prefix + "ProcessPercent", this.ProcessPercent);
            this.SetParamSimple(map, prefix + "KibanaAlteringPublicAccess", this.KibanaAlteringPublicAccess);
            this.SetParamSimple(map, prefix + "HasKernelUpgrade", this.HasKernelUpgrade);
            this.SetParamSimple(map, prefix + "CdcId", this.CdcId);
            this.SetParamSimple(map, prefix + "KibanaPrivateVip", this.KibanaPrivateVip);
            this.SetParamSimple(map, prefix + "CustomKibanaPrivateUrl", this.CustomKibanaPrivateUrl);
            this.SetParamArrayObj(map, prefix + "OutboundPublicAcls.", this.OutboundPublicAcls);
            this.SetParamSimple(map, prefix + "NetConnectScheme", this.NetConnectScheme);
            this.SetParamSimple(map, prefix + "DisasterRecoverGroupAffinity", this.DisasterRecoverGroupAffinity);
            this.SetParamSimple(map, prefix + "SubProductCode", this.SubProductCode);
            this.SetParamSimple(map, prefix + "CosBucketStorageSize", this.CosBucketStorageSize);
            this.SetParamSimple(map, prefix + "ReadWriteMode", this.ReadWriteMode);
            this.SetParamSimple(map, prefix + "EnableScheduleRecoverGroup", this.EnableScheduleRecoverGroup);
            this.SetParamObj(map, prefix + "EnableScheduleOperationDuration.", this.EnableScheduleOperationDuration);
            this.SetParamSimple(map, prefix + "EnableDestroyProtection", this.EnableDestroyProtection);
            this.SetParamSimple(map, prefix + "ShowKibanaIpPort", this.ShowKibanaIpPort);
            this.SetParamSimple(map, prefix + "IsCdzLite", this.IsCdzLite);
            this.SetParamSimple(map, prefix + "EsPrivateTcpUrl", this.EsPrivateTcpUrl);
            this.SetParamSimple(map, prefix + "IsInRecycleBin", this.IsInRecycleBin);
            this.SetParamSimple(map, prefix + "RecycleLockEnabled", this.RecycleLockEnabled);
            this.SetParamSimple(map, prefix + "MayDestroyPoint", this.MayDestroyPoint);
            this.SetParamSimple(map, prefix + "DelayDestroyInterval", this.DelayDestroyInterval);
            this.SetParamSimple(map, prefix + "EnableAutoReplace", this.EnableAutoReplace);
            this.SetParamSimple(map, prefix + "OpenMTLS", this.OpenMTLS);
            this.SetParamSimple(map, prefix + "ServerCertSource", this.ServerCertSource);
            this.SetParamSimple(map, prefix + "OldEsVip", this.OldEsVip);
            this.SetParamSimple(map, prefix + "OldEsPrivateTcpUrl", this.OldEsPrivateTcpUrl);
            this.SetParamSimple(map, prefix + "NeedOfflineOldNodesNotify", this.NeedOfflineOldNodesNotify);
            this.SetParamSimple(map, prefix + "LvmStatus", this.LvmStatus);
            this.SetParamSimple(map, prefix + "LvmSwitchFlowId", this.LvmSwitchFlowId);
            this.SetParamSimple(map, prefix + "TlsVersion", this.TlsVersion);
        }
    }
}

