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

namespace TencentCloud.Oceanus.V20190422.Models
{
    using System.Collections.Generic;

    public class Cluster : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>集群 ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClusterId")]
        public string ClusterId{ get; set; }

        /// <summary>
        /// <p>集群名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// <p>地域</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Region")]
        public string Region{ get; set; }

        /// <summary>
        /// <p>用户 AppID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AppId")]
        public ulong? AppId{ get; set; }

        /// <summary>
        /// <p>主账号 UIN</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OwnerUin")]
        public string OwnerUin{ get; set; }

        /// <summary>
        /// <p>创建者 UIN</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreatorUin")]
        public string CreatorUin{ get; set; }

        /// <summary>
        /// <p>集群状态, 1 未初始化,3 初始化中，2 运行中</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public long? Status{ get; set; }

        /// <summary>
        /// <p>描述</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Remark")]
        public string Remark{ get; set; }

        /// <summary>
        /// <p>集群创建时间</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateTime")]
        public string CreateTime{ get; set; }

        /// <summary>
        /// <p>最后一次操作集群的时间</p><p>默认值：-</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpdateTime")]
        public string UpdateTime{ get; set; }

        /// <summary>
        /// <p>CU 数量</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CuNum")]
        public ulong? CuNum{ get; set; }

        /// <summary>
        /// <p>CU 内存规格</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CuMem")]
        public ulong? CuMem{ get; set; }

        /// <summary>
        /// <p>可用区</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Zone")]
        public string Zone{ get; set; }

        /// <summary>
        /// <p>状态描述</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StatusDesc")]
        public string StatusDesc{ get; set; }

        /// <summary>
        /// <p>网络</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CCNs")]
        public CCN[] CCNs{ get; set; }

        /// <summary>
        /// <p>网络</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NetEnvironmentType")]
        public ulong? NetEnvironmentType{ get; set; }

        /// <summary>
        /// <p>空闲 CU</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FreeCuNum")]
        public long? FreeCuNum{ get; set; }

        /// <summary>
        /// <p>集群绑定的标签</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Tags")]
        public Tag[] Tags{ get; set; }

        /// <summary>
        /// <p>集群隔离时间; 没隔离时间，则为 -</p><p>默认值：-</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsolatedTime")]
        public string IsolatedTime{ get; set; }

        /// <summary>
        /// <p>集群过期时间; 没过期概念，则为 -</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExpireTime")]
        public string ExpireTime{ get; set; }

        /// <summary>
        /// <p>距离过期还有多少秒; 没过期概念，则为 -</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SecondsUntilExpiry")]
        public string SecondsUntilExpiry{ get; set; }

        /// <summary>
        /// <p>自动续费标记，0 表示默认状态 (用户未设置，即初始状态，用户开通了预付费不停服特权会进行自动续费)， 1 表示自动续费，2表示明确不自动续费(用户设置)</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AutoRenewFlag")]
        public long? AutoRenewFlag{ get; set; }

        /// <summary>
        /// <p>集群的默认 COS 存储桶</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DefaultCOSBucket")]
        public string DefaultCOSBucket{ get; set; }

        /// <summary>
        /// <p>集群的CLS 日志集 LogSet</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CLSLogSet")]
        public string CLSLogSet{ get; set; }

        /// <summary>
        /// <p>集群的CLS 日志主题 TopicId</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CLSTopicId")]
        public string CLSTopicId{ get; set; }

        /// <summary>
        /// <p>集群的CLS 日志集  名字</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CLSLogName")]
        public string CLSLogName{ get; set; }

        /// <summary>
        /// <p>集群的CLS 日志主题  名字</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CLSTopicName")]
        public string CLSTopicName{ get; set; }

        /// <summary>
        /// <p>集群的版本信息</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Version")]
        public ClusterVersion Version{ get; set; }

        /// <summary>
        /// <p>细粒度资源下的空闲CU</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FreeCu")]
        public float? FreeCu{ get; set; }

        /// <summary>
        /// <p>集群的默认日志采集配置</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DefaultLogCollectConf")]
        public string DefaultLogCollectConf{ get; set; }

        /// <summary>
        /// <p>取值：0-没有设置，1-已设置，2-不允许设置</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CustomizedDNSEnabled")]
        public long? CustomizedDNSEnabled{ get; set; }

        /// <summary>
        /// <p>空间信息</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Correlations")]
        public WorkSpaceClusterItem[] Correlations{ get; set; }

        /// <summary>
        /// <p>运行CU</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RunningCu")]
        public float? RunningCu{ get; set; }

        /// <summary>
        /// <p>0 后付费,1 预付费</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PayMode")]
        public long? PayMode{ get; set; }

        /// <summary>
        /// <p>前端区分 集群是否需要2CU逻辑 因为历史集群 变配不需要, default 1  新集群都需要</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsNeedManageNode")]
        public long? IsNeedManageNode{ get; set; }

        /// <summary>
        /// <p>session集群信息</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClusterSessions")]
        public ClusterSession[] ClusterSessions{ get; set; }

        /// <summary>
        /// <p>V3版本 = 2</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ArchGeneration")]
        public ulong? ArchGeneration{ get; set; }

        /// <summary>
        /// <p>0:TKE, 1:EKS</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClusterType")]
        public ulong? ClusterType{ get; set; }

        /// <summary>
        /// <p>订单信息</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Orders")]
        public Order[] Orders{ get; set; }

        /// <summary>
        /// <p>Gateway信息</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SqlGateways")]
        public SqlGatewayItem[] SqlGateways{ get; set; }

        /// <summary>
        /// <p>0 公网访问 // 1 内网访问</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WebUIType")]
        public long? WebUIType{ get; set; }

        /// <summary>
        /// <p>2 独享集群</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Type")]
        public long? Type{ get; set; }

        /// <summary>
        /// <p>子eks集群</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubEks")]
        public SubEks SubEks{ get; set; }

        /// <summary>
        /// <p>上级集群</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AgentSerialId")]
        public string AgentSerialId{ get; set; }

        /// <summary>
        /// <p>资源类型</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceType")]
        public long? ResourceType{ get; set; }

        /// <summary>
        /// <p>集群类型</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BillingResourceMode")]
        public string BillingResourceMode{ get; set; }

        /// <summary>
        /// <p>Cu比例</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MemRatio")]
        public long? MemRatio{ get; set; }

        /// <summary>
        /// <p>是否开启跨租户弹性网卡</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CrossTenantEniMode")]
        public long? CrossTenantEniMode{ get; set; }

        /// <summary>
        /// <p>总的CPU</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TotalCpu")]
        public float? TotalCpu{ get; set; }

        /// <summary>
        /// <p>总的内存</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TotalMem")]
        public float? TotalMem{ get; set; }

        /// <summary>
        /// <p>运行的CPU</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RunningCpu")]
        public float? RunningCpu{ get; set; }

        /// <summary>
        /// <p>运行的内存</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RunningMem")]
        public float? RunningMem{ get; set; }

        /// <summary>
        /// <p>setats集群</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Setats")]
        public Setats Setats{ get; set; }

        /// <summary>
        /// <p>[]</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Yarns")]
        public HadoopYarnItem[] Yarns{ get; set; }

        /// <summary>
        /// <p>0 单可用区 1多可用区</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DeploymentMode")]
        public long? DeploymentMode{ get; set; }

        /// <summary>
        /// <p>备可用区</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SlaveZones")]
        public SlaveZone[] SlaveZones{ get; set; }

        /// <summary>
        /// <p>集群的日志cos存储</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LogCOSBucket")]
        public string LogCOSBucket{ get; set; }

        /// <summary>
        /// <p>Cdc集群Id</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CdcId")]
        public string CdcId{ get; set; }

        /// <summary>
        /// <p>集群进度</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClusterProcessMsg")]
        public string ClusterProcessMsg{ get; set; }

        /// <summary>
        /// <p>单作业最大可配置 CU 数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MaxCuPerJob")]
        public long? MaxCuPerJob{ get; set; }

        /// <summary>
        /// <p>元数据服务信息</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HiveMetastore")]
        public HiveMetastoreInfo HiveMetastore{ get; set; }

        /// <summary>
        /// <p>安全组</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SecurityGroupIds")]
        public string[] SecurityGroupIds{ get; set; }

        /// <summary>
        /// <p>弹性网卡方案，0：POD弹性网卡，1：Node弹性网卡。</p><p>枚举值：</p><ul><li>0： POD弹性网卡</li><li>1： Node弹性网卡</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NetEniType")]
        public long? NetEniType{ get; set; }

        /// <summary>
        /// <p>桶列表信息</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClusterBuckets")]
        public ClusterBucketInfo[] ClusterBuckets{ get; set; }

        /// <summary>
        /// <p>集群隔离时间，0为7天，1为15天</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsolationPolicyVersion")]
        public long? IsolationPolicyVersion{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ClusterId", this.ClusterId);
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "Region", this.Region);
            this.SetParamSimple(map, prefix + "AppId", this.AppId);
            this.SetParamSimple(map, prefix + "OwnerUin", this.OwnerUin);
            this.SetParamSimple(map, prefix + "CreatorUin", this.CreatorUin);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "Remark", this.Remark);
            this.SetParamSimple(map, prefix + "CreateTime", this.CreateTime);
            this.SetParamSimple(map, prefix + "UpdateTime", this.UpdateTime);
            this.SetParamSimple(map, prefix + "CuNum", this.CuNum);
            this.SetParamSimple(map, prefix + "CuMem", this.CuMem);
            this.SetParamSimple(map, prefix + "Zone", this.Zone);
            this.SetParamSimple(map, prefix + "StatusDesc", this.StatusDesc);
            this.SetParamArrayObj(map, prefix + "CCNs.", this.CCNs);
            this.SetParamSimple(map, prefix + "NetEnvironmentType", this.NetEnvironmentType);
            this.SetParamSimple(map, prefix + "FreeCuNum", this.FreeCuNum);
            this.SetParamArrayObj(map, prefix + "Tags.", this.Tags);
            this.SetParamSimple(map, prefix + "IsolatedTime", this.IsolatedTime);
            this.SetParamSimple(map, prefix + "ExpireTime", this.ExpireTime);
            this.SetParamSimple(map, prefix + "SecondsUntilExpiry", this.SecondsUntilExpiry);
            this.SetParamSimple(map, prefix + "AutoRenewFlag", this.AutoRenewFlag);
            this.SetParamSimple(map, prefix + "DefaultCOSBucket", this.DefaultCOSBucket);
            this.SetParamSimple(map, prefix + "CLSLogSet", this.CLSLogSet);
            this.SetParamSimple(map, prefix + "CLSTopicId", this.CLSTopicId);
            this.SetParamSimple(map, prefix + "CLSLogName", this.CLSLogName);
            this.SetParamSimple(map, prefix + "CLSTopicName", this.CLSTopicName);
            this.SetParamObj(map, prefix + "Version.", this.Version);
            this.SetParamSimple(map, prefix + "FreeCu", this.FreeCu);
            this.SetParamSimple(map, prefix + "DefaultLogCollectConf", this.DefaultLogCollectConf);
            this.SetParamSimple(map, prefix + "CustomizedDNSEnabled", this.CustomizedDNSEnabled);
            this.SetParamArrayObj(map, prefix + "Correlations.", this.Correlations);
            this.SetParamSimple(map, prefix + "RunningCu", this.RunningCu);
            this.SetParamSimple(map, prefix + "PayMode", this.PayMode);
            this.SetParamSimple(map, prefix + "IsNeedManageNode", this.IsNeedManageNode);
            this.SetParamArrayObj(map, prefix + "ClusterSessions.", this.ClusterSessions);
            this.SetParamSimple(map, prefix + "ArchGeneration", this.ArchGeneration);
            this.SetParamSimple(map, prefix + "ClusterType", this.ClusterType);
            this.SetParamArrayObj(map, prefix + "Orders.", this.Orders);
            this.SetParamArrayObj(map, prefix + "SqlGateways.", this.SqlGateways);
            this.SetParamSimple(map, prefix + "WebUIType", this.WebUIType);
            this.SetParamSimple(map, prefix + "Type", this.Type);
            this.SetParamObj(map, prefix + "SubEks.", this.SubEks);
            this.SetParamSimple(map, prefix + "AgentSerialId", this.AgentSerialId);
            this.SetParamSimple(map, prefix + "ResourceType", this.ResourceType);
            this.SetParamSimple(map, prefix + "BillingResourceMode", this.BillingResourceMode);
            this.SetParamSimple(map, prefix + "MemRatio", this.MemRatio);
            this.SetParamSimple(map, prefix + "CrossTenantEniMode", this.CrossTenantEniMode);
            this.SetParamSimple(map, prefix + "TotalCpu", this.TotalCpu);
            this.SetParamSimple(map, prefix + "TotalMem", this.TotalMem);
            this.SetParamSimple(map, prefix + "RunningCpu", this.RunningCpu);
            this.SetParamSimple(map, prefix + "RunningMem", this.RunningMem);
            this.SetParamObj(map, prefix + "Setats.", this.Setats);
            this.SetParamArrayObj(map, prefix + "Yarns.", this.Yarns);
            this.SetParamSimple(map, prefix + "DeploymentMode", this.DeploymentMode);
            this.SetParamArrayObj(map, prefix + "SlaveZones.", this.SlaveZones);
            this.SetParamSimple(map, prefix + "LogCOSBucket", this.LogCOSBucket);
            this.SetParamSimple(map, prefix + "CdcId", this.CdcId);
            this.SetParamSimple(map, prefix + "ClusterProcessMsg", this.ClusterProcessMsg);
            this.SetParamSimple(map, prefix + "MaxCuPerJob", this.MaxCuPerJob);
            this.SetParamObj(map, prefix + "HiveMetastore.", this.HiveMetastore);
            this.SetParamArraySimple(map, prefix + "SecurityGroupIds.", this.SecurityGroupIds);
            this.SetParamSimple(map, prefix + "NetEniType", this.NetEniType);
            this.SetParamArrayObj(map, prefix + "ClusterBuckets.", this.ClusterBuckets);
            this.SetParamSimple(map, prefix + "IsolationPolicyVersion", this.IsolationPolicyVersion);
        }
    }
}

