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

namespace TencentCloud.Tione.V20211111.Models
{
    using System.Collections.Generic;

    public class ServiceGroup : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>服务组id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ServiceGroupId")]
        public string ServiceGroupId{ get; set; }

        /// <summary>
        /// <p>服务组名</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ServiceGroupName")]
        public string ServiceGroupName{ get; set; }

        /// <summary>
        /// <p>创建者</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreatedBy")]
        public string CreatedBy{ get; set; }

        /// <summary>
        /// <p>创建时间</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateTime")]
        public string CreateTime{ get; set; }

        /// <summary>
        /// <p>更新时间</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpdateTime")]
        public string UpdateTime{ get; set; }

        /// <summary>
        /// <p>主账号</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Uin")]
        public string Uin{ get; set; }

        /// <summary>
        /// <p>服务组下服务总数</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ServiceCount")]
        public ulong? ServiceCount{ get; set; }

        /// <summary>
        /// <p>服务组下在运行的服务数量</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RunningServiceCount")]
        public ulong? RunningServiceCount{ get; set; }

        /// <summary>
        /// <p>服务描述</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Services")]
        public Service[] Services{ get; set; }

        /// <summary>
        /// <p>服务组状态，与服务一致<br> CREATING 创建中<br>     CREATE_FAILED 创建失败<br>     Normal    正常运行中<br>     Stopped  已停止<br>     Stopping 停止中<br>     Abnormal 异常<br>     Pending 启动中<br>     Waiting 就绪中</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public string Status{ get; set; }

        /// <summary>
        /// <p>服务组标签</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Tags")]
        public Tag[] Tags{ get; set; }

        /// <summary>
        /// <p>服务组下最高版本</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LatestVersion")]
        public string LatestVersion{ get; set; }

        /// <summary>
        /// <p>服务的业务状态<br>CREATING 创建中<br>     CREATE_FAILED 创建失败<br>     ARREARS_STOP 因欠费被强制停止<br>     BILLING 计费中<br>     WHITELIST_USING 白名单试用中<br>     WHITELIST_STOP 白名单额度不足</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BusinessStatus")]
        public string BusinessStatus{ get; set; }

        /// <summary>
        /// <p>服务的计费信息</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BillingInfo")]
        public string BillingInfo{ get; set; }

        /// <summary>
        /// <p>服务的创建来源</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateSource")]
        public string CreateSource{ get; set; }

        /// <summary>
        /// <p>服务组的权重更新状态<br>UPDATING 更新中<br>     UPDATED 更新成功<br>     UPDATE_FAILED 更新失败</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WeightUpdateStatus")]
        public string WeightUpdateStatus{ get; set; }

        /// <summary>
        /// <p>服务组下运行的pod数量</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ReplicasCount")]
        public ulong? ReplicasCount{ get; set; }

        /// <summary>
        /// <p>服务组下期望的pod数</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AvailableReplicasCount")]
        public ulong? AvailableReplicasCount{ get; set; }

        /// <summary>
        /// <p>服务组的subuin</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubUin")]
        public string SubUin{ get; set; }

        /// <summary>
        /// <p>服务组的app_id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AppId")]
        public long? AppId{ get; set; }

        /// <summary>
        /// <p>是否开启鉴权</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AuthorizationEnable")]
        public bool? AuthorizationEnable{ get; set; }

        /// <summary>
        /// <p>限流鉴权 token 列表</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AuthTokens")]
        public AuthToken[] AuthTokens{ get; set; }

        /// <summary>
        /// <p>用于监控的创建来源字段</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MonitorSource")]
        public string MonitorSource{ get; set; }

        /// <summary>
        /// <p>子用户的 nickname</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubUinName")]
        public string SubUinName{ get; set; }

        /// <summary>
        /// <p>网关日志投递相关配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GatewayLogConfig")]
        public LogConfig GatewayLogConfig{ get; set; }

        /// <summary>
        /// <p>网关路由相关配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GatewayConfig")]
        public GatewayConfig GatewayConfig{ get; set; }

        /// <summary>
        /// <p>变更服务的子账户</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Changer")]
        public string Changer{ get; set; }

        /// <summary>
        /// <p>变更服务的子账户名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ChangerName")]
        public string ChangerName{ get; set; }

        /// <summary>
        /// <p>智能路由（SmartRouter）配置与运行时状态。未开启时该字段为空</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SmartRouter")]
        public SmartRouter SmartRouter{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ServiceGroupId", this.ServiceGroupId);
            this.SetParamSimple(map, prefix + "ServiceGroupName", this.ServiceGroupName);
            this.SetParamSimple(map, prefix + "CreatedBy", this.CreatedBy);
            this.SetParamSimple(map, prefix + "CreateTime", this.CreateTime);
            this.SetParamSimple(map, prefix + "UpdateTime", this.UpdateTime);
            this.SetParamSimple(map, prefix + "Uin", this.Uin);
            this.SetParamSimple(map, prefix + "ServiceCount", this.ServiceCount);
            this.SetParamSimple(map, prefix + "RunningServiceCount", this.RunningServiceCount);
            this.SetParamArrayObj(map, prefix + "Services.", this.Services);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamArrayObj(map, prefix + "Tags.", this.Tags);
            this.SetParamSimple(map, prefix + "LatestVersion", this.LatestVersion);
            this.SetParamSimple(map, prefix + "BusinessStatus", this.BusinessStatus);
            this.SetParamSimple(map, prefix + "BillingInfo", this.BillingInfo);
            this.SetParamSimple(map, prefix + "CreateSource", this.CreateSource);
            this.SetParamSimple(map, prefix + "WeightUpdateStatus", this.WeightUpdateStatus);
            this.SetParamSimple(map, prefix + "ReplicasCount", this.ReplicasCount);
            this.SetParamSimple(map, prefix + "AvailableReplicasCount", this.AvailableReplicasCount);
            this.SetParamSimple(map, prefix + "SubUin", this.SubUin);
            this.SetParamSimple(map, prefix + "AppId", this.AppId);
            this.SetParamSimple(map, prefix + "AuthorizationEnable", this.AuthorizationEnable);
            this.SetParamArrayObj(map, prefix + "AuthTokens.", this.AuthTokens);
            this.SetParamSimple(map, prefix + "MonitorSource", this.MonitorSource);
            this.SetParamSimple(map, prefix + "SubUinName", this.SubUinName);
            this.SetParamObj(map, prefix + "GatewayLogConfig.", this.GatewayLogConfig);
            this.SetParamObj(map, prefix + "GatewayConfig.", this.GatewayConfig);
            this.SetParamSimple(map, prefix + "Changer", this.Changer);
            this.SetParamSimple(map, prefix + "ChangerName", this.ChangerName);
            this.SetParamObj(map, prefix + "SmartRouter.", this.SmartRouter);
        }
    }
}

