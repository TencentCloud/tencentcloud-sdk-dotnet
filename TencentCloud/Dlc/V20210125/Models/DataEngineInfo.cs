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

namespace TencentCloud.Dlc.V20210125.Models
{
    using System.Collections.Generic;

    public class DataEngineInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>DataEngine名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DataEngineName")]
        public string DataEngineName{ get; set; }

        /// <summary>
        /// <p>引擎类型 spark/presto</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EngineType")]
        public string EngineType{ get; set; }

        /// <summary>
        /// <p>集群资源类型 spark_private/presto_private/presto_cu/spark_cu</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClusterType")]
        public string ClusterType{ get; set; }

        /// <summary>
        /// <p>引用ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("QuotaId")]
        public string QuotaId{ get; set; }

        /// <summary>
        /// <p>数据引擎状态  -2已删除 -1失败 0初始化中 1挂起 2运行中 3准备删除 4删除中</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("State")]
        public long? State{ get; set; }

        /// <summary>
        /// <p>创建时间</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateTime")]
        public long? CreateTime{ get; set; }

        /// <summary>
        /// <p>更新时间</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpdateTime")]
        public long? UpdateTime{ get; set; }

        /// <summary>
        /// <p>集群规格</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Size")]
        public long? Size{ get; set; }

        /// <summary>
        /// <p>计费模式 0共享模式 1按量计费 2包年包月</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Mode")]
        public long? Mode{ get; set; }

        /// <summary>
        /// <p>最小集群数</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MinClusters")]
        public long? MinClusters{ get; set; }

        /// <summary>
        /// <p>最大集群数</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MaxClusters")]
        public long? MaxClusters{ get; set; }

        /// <summary>
        /// <p>是否自动恢复</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AutoResume")]
        public bool? AutoResume{ get; set; }

        /// <summary>
        /// <p>自动恢复时间</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SpendAfter")]
        public long? SpendAfter{ get; set; }

        /// <summary>
        /// <p>集群网段</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CidrBlock")]
        public string CidrBlock{ get; set; }

        /// <summary>
        /// <p>是否为默认引擎</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DefaultDataEngine")]
        public bool? DefaultDataEngine{ get; set; }

        /// <summary>
        /// <p>返回信息</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Message")]
        public string Message{ get; set; }

        /// <summary>
        /// <p>引擎id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DataEngineId")]
        public string DataEngineId{ get; set; }

        /// <summary>
        /// <p>操作者</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubAccountUin")]
        public string SubAccountUin{ get; set; }

        /// <summary>
        /// <p>到期时间</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExpireTime")]
        public string ExpireTime{ get; set; }

        /// <summary>
        /// <p>隔离时间</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsolatedTime")]
        public string IsolatedTime{ get; set; }

        /// <summary>
        /// <p>冲正时间</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ReversalTime")]
        public string ReversalTime{ get; set; }

        /// <summary>
        /// <p>用户名称</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UserAlias")]
        public string UserAlias{ get; set; }

        /// <summary>
        /// <p>标签对集合</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TagList")]
        public TagInfo[] TagList{ get; set; }

        /// <summary>
        /// <p>引擎拥有的权限</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Permissions")]
        public string[] Permissions{ get; set; }

        /// <summary>
        /// <p>是否自定挂起集群：false（默认）：不自动挂起、true：自动挂起</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AutoSuspend")]
        public bool? AutoSuspend{ get; set; }

        /// <summary>
        /// <p>定时启停集群策略：0（默认）：关闭定时策略、1：开启定时策略（注：定时启停策略与自动挂起策略互斥）</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CrontabResumeSuspend")]
        public long? CrontabResumeSuspend{ get; set; }

        /// <summary>
        /// <p>定时启停策略，复杂类型：包含启停时间、挂起集群策略</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CrontabResumeSuspendStrategy")]
        public CrontabResumeSuspendStrategy CrontabResumeSuspendStrategy{ get; set; }

        /// <summary>
        /// <p>引擎执行任务类型，有效值：SQL/BATCH</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EngineExecType")]
        public string EngineExecType{ get; set; }

        /// <summary>
        /// <p>自动续费标志，0，初始状态，默认不自动续费，若用户有预付费不停服特权，自动续费。1：自动续费。2：明确不自动续费</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RenewFlag")]
        public long? RenewFlag{ get; set; }

        /// <summary>
        /// <p>集群自动挂起时间</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AutoSuspendTime")]
        public long? AutoSuspendTime{ get; set; }

        /// <summary>
        /// <p>网络连接配置</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NetworkConnectionSet")]
        public NetworkConnection[] NetworkConnectionSet{ get; set; }

        /// <summary>
        /// <p>ui的跳转地址</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UiURL")]
        public string UiURL{ get; set; }

        /// <summary>
        /// <p>引擎的资源类型</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceType")]
        public string ResourceType{ get; set; }

        /// <summary>
        /// <p>集群镜像版本ID</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ImageVersionId")]
        public string ImageVersionId{ get; set; }

        /// <summary>
        /// <p>集群镜像小版本ID</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ChildImageVersionId")]
        public string ChildImageVersionId{ get; set; }

        /// <summary>
        /// <p>集群镜像版本名字</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ImageVersionName")]
        public string ImageVersionName{ get; set; }

        /// <summary>
        /// <p>是否开启备集群</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StartStandbyCluster")]
        public bool? StartStandbyCluster{ get; set; }

        /// <summary>
        /// <p>spark jar 包年包月集群是否开启弹性</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ElasticSwitch")]
        public bool? ElasticSwitch{ get; set; }

        /// <summary>
        /// <p>spark jar 包年包月集群弹性上限</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ElasticLimit")]
        public long? ElasticLimit{ get; set; }

        /// <summary>
        /// <p>是否为默认引擎</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DefaultHouse")]
        public bool? DefaultHouse{ get; set; }

        /// <summary>
        /// <p>单个集群任务最大并发数</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MaxConcurrency")]
        public long? MaxConcurrency{ get; set; }

        /// <summary>
        /// <p>任务排队上限时间</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TolerableQueueTime")]
        public long? TolerableQueueTime{ get; set; }

        /// <summary>
        /// <p>用户appid</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UserAppId")]
        public long? UserAppId{ get; set; }

        /// <summary>
        /// <p>用户uin</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UserUin")]
        public string UserUin{ get; set; }

        /// <summary>
        /// <p>SessionResourceTemplate</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SessionResourceTemplate")]
        public SessionResourceTemplate SessionResourceTemplate{ get; set; }

        /// <summary>
        /// <p>自动授权开关</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AutoAuthorization")]
        public bool? AutoAuthorization{ get; set; }

        /// <summary>
        /// <p>引擎版本，支持Native/SuperSQL</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EngineGeneration")]
        public string EngineGeneration{ get; set; }

        /// <summary>
        /// <p>引擎详细类型，支持：SparkSQL/SparkBatch/PrestoSQL/Kyuubi</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EngineTypeDetail")]
        public string EngineTypeDetail{ get; set; }

        /// <summary>
        /// <p>引擎网络ID</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EngineNetworkId")]
        public string EngineNetworkId{ get; set; }

        /// <summary>
        /// <p>标准引擎关联的资源组个数</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EngineResourceGroupCount")]
        public long? EngineResourceGroupCount{ get; set; }

        /// <summary>
        /// <p>引擎当前使用量（Cu）</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EngineResourceUsedCU")]
        public long? EngineResourceUsedCU{ get; set; }

        /// <summary>
        /// <p>引擎的访问信息</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AccessInfos")]
        public AccessInfo[] AccessInfos{ get; set; }

        /// <summary>
        /// <p>引擎所在网络名称</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EngineNetworkName")]
        public string EngineNetworkName{ get; set; }

        /// <summary>
        /// <p>是否使用预留池</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsPoolMode")]
        public string IsPoolMode{ get; set; }

        /// <summary>
        /// <p>是否支持AI，false: 不支持；true：支持</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsSupportAI")]
        public bool? IsSupportAI{ get; set; }

        /// <summary>
        /// <p>网关id</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GatewayId")]
        public string GatewayId{ get; set; }

        /// <summary>
        /// <p>网关状态</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GatewayState")]
        public long? GatewayState{ get; set; }

        /// <summary>
        /// <p>是否能执行AI任务</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsAIGateway")]
        public bool? IsAIGateway{ get; set; }

        /// <summary>
        /// <p>1:AI引擎，0:非AI引擎</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsAIEngine")]
        public long? IsAIEngine{ get; set; }

        /// <summary>
        /// <p>引擎资源弹性伸缩策略</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ScheduleElasticityConf")]
        public ScheduleElasticityConf ScheduleElasticityConf{ get; set; }

        /// <summary>
        /// <p>GPU 信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GPUInfo")]
        public GPUInfo GPUInfo{ get; set; }

        /// <summary>
        /// <p>GPU 使用量</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EngineResourceUsedGPU")]
        public long? EngineResourceUsedGPU{ get; set; }

        /// <summary>
        /// <p>GPU 总规格</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GPUTotalSize")]
        public long? GPUTotalSize{ get; set; }

        /// <summary>
        /// <p>GPU 机型</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceModel")]
        public string InstanceModel{ get; set; }

        /// <summary>
        /// <p>节点数量</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NodeNum")]
        public long? NodeNum{ get; set; }

        /// <summary>
        /// <p>引擎规格，包含负载弹性或分时弹性</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SizeWithElastic")]
        public ulong? SizeWithElastic{ get; set; }

        /// <summary>
        /// <p>最大弹性值，包含负载弹性或分时弹性</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MaxElasticSize")]
        public ulong? MaxElasticSize{ get; set; }

        /// <summary>
        /// <p>当前查询身份及地域的租户类型</p><p>枚举值：</p><ul><li>0： Hybris</li><li>1： TCC单租</li><li>2： TCC多租</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EngineTenantType")]
        public long? EngineTenantType{ get; set; }

        /// <summary>
        /// <p>是否支持多租</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SupportTccMultiTenant")]
        public bool? SupportTccMultiTenant{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "DataEngineName", this.DataEngineName);
            this.SetParamSimple(map, prefix + "EngineType", this.EngineType);
            this.SetParamSimple(map, prefix + "ClusterType", this.ClusterType);
            this.SetParamSimple(map, prefix + "QuotaId", this.QuotaId);
            this.SetParamSimple(map, prefix + "State", this.State);
            this.SetParamSimple(map, prefix + "CreateTime", this.CreateTime);
            this.SetParamSimple(map, prefix + "UpdateTime", this.UpdateTime);
            this.SetParamSimple(map, prefix + "Size", this.Size);
            this.SetParamSimple(map, prefix + "Mode", this.Mode);
            this.SetParamSimple(map, prefix + "MinClusters", this.MinClusters);
            this.SetParamSimple(map, prefix + "MaxClusters", this.MaxClusters);
            this.SetParamSimple(map, prefix + "AutoResume", this.AutoResume);
            this.SetParamSimple(map, prefix + "SpendAfter", this.SpendAfter);
            this.SetParamSimple(map, prefix + "CidrBlock", this.CidrBlock);
            this.SetParamSimple(map, prefix + "DefaultDataEngine", this.DefaultDataEngine);
            this.SetParamSimple(map, prefix + "Message", this.Message);
            this.SetParamSimple(map, prefix + "DataEngineId", this.DataEngineId);
            this.SetParamSimple(map, prefix + "SubAccountUin", this.SubAccountUin);
            this.SetParamSimple(map, prefix + "ExpireTime", this.ExpireTime);
            this.SetParamSimple(map, prefix + "IsolatedTime", this.IsolatedTime);
            this.SetParamSimple(map, prefix + "ReversalTime", this.ReversalTime);
            this.SetParamSimple(map, prefix + "UserAlias", this.UserAlias);
            this.SetParamArrayObj(map, prefix + "TagList.", this.TagList);
            this.SetParamArraySimple(map, prefix + "Permissions.", this.Permissions);
            this.SetParamSimple(map, prefix + "AutoSuspend", this.AutoSuspend);
            this.SetParamSimple(map, prefix + "CrontabResumeSuspend", this.CrontabResumeSuspend);
            this.SetParamObj(map, prefix + "CrontabResumeSuspendStrategy.", this.CrontabResumeSuspendStrategy);
            this.SetParamSimple(map, prefix + "EngineExecType", this.EngineExecType);
            this.SetParamSimple(map, prefix + "RenewFlag", this.RenewFlag);
            this.SetParamSimple(map, prefix + "AutoSuspendTime", this.AutoSuspendTime);
            this.SetParamArrayObj(map, prefix + "NetworkConnectionSet.", this.NetworkConnectionSet);
            this.SetParamSimple(map, prefix + "UiURL", this.UiURL);
            this.SetParamSimple(map, prefix + "ResourceType", this.ResourceType);
            this.SetParamSimple(map, prefix + "ImageVersionId", this.ImageVersionId);
            this.SetParamSimple(map, prefix + "ChildImageVersionId", this.ChildImageVersionId);
            this.SetParamSimple(map, prefix + "ImageVersionName", this.ImageVersionName);
            this.SetParamSimple(map, prefix + "StartStandbyCluster", this.StartStandbyCluster);
            this.SetParamSimple(map, prefix + "ElasticSwitch", this.ElasticSwitch);
            this.SetParamSimple(map, prefix + "ElasticLimit", this.ElasticLimit);
            this.SetParamSimple(map, prefix + "DefaultHouse", this.DefaultHouse);
            this.SetParamSimple(map, prefix + "MaxConcurrency", this.MaxConcurrency);
            this.SetParamSimple(map, prefix + "TolerableQueueTime", this.TolerableQueueTime);
            this.SetParamSimple(map, prefix + "UserAppId", this.UserAppId);
            this.SetParamSimple(map, prefix + "UserUin", this.UserUin);
            this.SetParamObj(map, prefix + "SessionResourceTemplate.", this.SessionResourceTemplate);
            this.SetParamSimple(map, prefix + "AutoAuthorization", this.AutoAuthorization);
            this.SetParamSimple(map, prefix + "EngineGeneration", this.EngineGeneration);
            this.SetParamSimple(map, prefix + "EngineTypeDetail", this.EngineTypeDetail);
            this.SetParamSimple(map, prefix + "EngineNetworkId", this.EngineNetworkId);
            this.SetParamSimple(map, prefix + "EngineResourceGroupCount", this.EngineResourceGroupCount);
            this.SetParamSimple(map, prefix + "EngineResourceUsedCU", this.EngineResourceUsedCU);
            this.SetParamArrayObj(map, prefix + "AccessInfos.", this.AccessInfos);
            this.SetParamSimple(map, prefix + "EngineNetworkName", this.EngineNetworkName);
            this.SetParamSimple(map, prefix + "IsPoolMode", this.IsPoolMode);
            this.SetParamSimple(map, prefix + "IsSupportAI", this.IsSupportAI);
            this.SetParamSimple(map, prefix + "GatewayId", this.GatewayId);
            this.SetParamSimple(map, prefix + "GatewayState", this.GatewayState);
            this.SetParamSimple(map, prefix + "IsAIGateway", this.IsAIGateway);
            this.SetParamSimple(map, prefix + "IsAIEngine", this.IsAIEngine);
            this.SetParamObj(map, prefix + "ScheduleElasticityConf.", this.ScheduleElasticityConf);
            this.SetParamObj(map, prefix + "GPUInfo.", this.GPUInfo);
            this.SetParamSimple(map, prefix + "EngineResourceUsedGPU", this.EngineResourceUsedGPU);
            this.SetParamSimple(map, prefix + "GPUTotalSize", this.GPUTotalSize);
            this.SetParamSimple(map, prefix + "InstanceModel", this.InstanceModel);
            this.SetParamSimple(map, prefix + "NodeNum", this.NodeNum);
            this.SetParamSimple(map, prefix + "SizeWithElastic", this.SizeWithElastic);
            this.SetParamSimple(map, prefix + "MaxElasticSize", this.MaxElasticSize);
            this.SetParamSimple(map, prefix + "EngineTenantType", this.EngineTenantType);
            this.SetParamSimple(map, prefix + "SupportTccMultiTenant", this.SupportTccMultiTenant);
        }
    }
}

