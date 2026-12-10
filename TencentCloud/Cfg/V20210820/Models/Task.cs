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

namespace TencentCloud.Cfg.V20210820.Models
{
    using System.Collections.Generic;

    public class Task : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 任务ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskId")]
        public long? TaskId{ get; set; }

        /// <summary>
        /// 任务标题
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskTitle")]
        public string TaskTitle{ get; set; }

        /// <summary>
        /// 任务描述
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskDescription")]
        public string TaskDescription{ get; set; }

        /// <summary>
        /// 自定义标签
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskTag")]
        public string TaskTag{ get; set; }

        /// <summary>
        /// 任务状态，1001--未开始  1002--进行中（执行）1003--进行中（暂停）1004--执行结束
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskStatus")]
        public long? TaskStatus{ get; set; }

        /// <summary>
        /// 任务结束状态，表明任务以何种状态结束: 0 -- 尚未结束，1 -- 成功，2-- 失败，3--终止
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskStatusType")]
        public long? TaskStatusType{ get; set; }

        /// <summary>
        /// 保护策略
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskProtectStrategy")]
        public string TaskProtectStrategy{ get; set; }

        /// <summary>
        /// 任务创建时间
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskCreateTime")]
        public string TaskCreateTime{ get; set; }

        /// <summary>
        /// 任务更新时间
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskUpdateTime")]
        public string TaskUpdateTime{ get; set; }

        /// <summary>
        /// 任务动作组
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskGroups")]
        public TaskGroup[] TaskGroups{ get; set; }

        /// <summary>
        /// 开始时间
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskStartTime")]
        public string TaskStartTime{ get; set; }

        /// <summary>
        /// 结束时间
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskEndTime")]
        public string TaskEndTime{ get; set; }

        /// <summary>
        /// 是否符合预期。1：符合预期，2：不符合预期
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskExpect")]
        public long? TaskExpect{ get; set; }

        /// <summary>
        /// 演习记录
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskSummary")]
        public string TaskSummary{ get; set; }

        /// <summary>
        /// 任务模式。1:手工执行，2:自动执行
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskMode")]
        public long? TaskMode{ get; set; }

        /// <summary>
        /// 自动暂停时长。单位分钟
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskPauseDuration")]
        public long? TaskPauseDuration{ get; set; }

        /// <summary>
        /// 演练创建者Uin
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskOwnerUin")]
        public string TaskOwnerUin{ get; set; }

        /// <summary>
        /// 地域ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskRegionId")]
        public long? TaskRegionId{ get; set; }

        /// <summary>
        /// 监控指标列表
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskMonitors")]
        public TaskMonitor[] TaskMonitors{ get; set; }

        /// <summary>
        /// 保护策略
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskPolicy")]
        public DescribePolicy TaskPolicy{ get; set; }

        /// <summary>
        /// 标签列表
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Tags")]
        public TagWithDescribe[] Tags{ get; set; }

        /// <summary>
        /// 关联的演练计划ID
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskPlanId")]
        public long? TaskPlanId{ get; set; }

        /// <summary>
        /// 关联的演练计划名称
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskPlanTitle")]
        public string TaskPlanTitle{ get; set; }

        /// <summary>
        /// 关联的应用ID
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ApplicationId")]
        public string ApplicationId{ get; set; }

        /// <summary>
        /// 关联的应用名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ApplicationName")]
        public string ApplicationName{ get; set; }

        /// <summary>
        /// 关联的告警指标
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AlarmPolicy")]
        public string[] AlarmPolicy{ get; set; }

        /// <summary>
        /// 关联的APM服务
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ApmServiceList")]
        public ApmServiceInfo[] ApmServiceList{ get; set; }

        /// <summary>
        /// 关联的隐患验证项ID
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VerifyId")]
        public ulong? VerifyId{ get; set; }

        /// <summary>
        /// 护栏处理方式，1--顺序回滚，2--演练暂停
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PolicyDealType")]
        public long? PolicyDealType{ get; set; }

        /// <summary>
        /// 计划开始时间
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskPlanStartTime")]
        public string TaskPlanStartTime{ get; set; }

        /// <summary>
        /// 计划结束时间
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskPlanEndTime")]
        public string TaskPlanEndTime{ get; set; }

        /// <summary>
        /// 人员组织
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskOrg")]
        public TaskOrg[] TaskOrg{ get; set; }

        /// <summary>
        /// 问题和改进
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskIssue")]
        public string TaskIssue{ get; set; }

        /// <summary>
        /// region信息
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskRegionName")]
        public string TaskRegionName{ get; set; }

        /// <summary>
        /// 架构ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskArchId")]
        public string TaskArchId{ get; set; }

        /// <summary>
        /// 演练场景
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskScenario")]
        public TaskTarget[] TaskScenario{ get; set; }

        /// <summary>
        /// 演练目的
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskPurpose")]
        public TaskTarget[] TaskPurpose{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "TaskId", this.TaskId);
            this.SetParamSimple(map, prefix + "TaskTitle", this.TaskTitle);
            this.SetParamSimple(map, prefix + "TaskDescription", this.TaskDescription);
            this.SetParamSimple(map, prefix + "TaskTag", this.TaskTag);
            this.SetParamSimple(map, prefix + "TaskStatus", this.TaskStatus);
            this.SetParamSimple(map, prefix + "TaskStatusType", this.TaskStatusType);
            this.SetParamSimple(map, prefix + "TaskProtectStrategy", this.TaskProtectStrategy);
            this.SetParamSimple(map, prefix + "TaskCreateTime", this.TaskCreateTime);
            this.SetParamSimple(map, prefix + "TaskUpdateTime", this.TaskUpdateTime);
            this.SetParamArrayObj(map, prefix + "TaskGroups.", this.TaskGroups);
            this.SetParamSimple(map, prefix + "TaskStartTime", this.TaskStartTime);
            this.SetParamSimple(map, prefix + "TaskEndTime", this.TaskEndTime);
            this.SetParamSimple(map, prefix + "TaskExpect", this.TaskExpect);
            this.SetParamSimple(map, prefix + "TaskSummary", this.TaskSummary);
            this.SetParamSimple(map, prefix + "TaskMode", this.TaskMode);
            this.SetParamSimple(map, prefix + "TaskPauseDuration", this.TaskPauseDuration);
            this.SetParamSimple(map, prefix + "TaskOwnerUin", this.TaskOwnerUin);
            this.SetParamSimple(map, prefix + "TaskRegionId", this.TaskRegionId);
            this.SetParamArrayObj(map, prefix + "TaskMonitors.", this.TaskMonitors);
            this.SetParamObj(map, prefix + "TaskPolicy.", this.TaskPolicy);
            this.SetParamArrayObj(map, prefix + "Tags.", this.Tags);
            this.SetParamSimple(map, prefix + "TaskPlanId", this.TaskPlanId);
            this.SetParamSimple(map, prefix + "TaskPlanTitle", this.TaskPlanTitle);
            this.SetParamSimple(map, prefix + "ApplicationId", this.ApplicationId);
            this.SetParamSimple(map, prefix + "ApplicationName", this.ApplicationName);
            this.SetParamArraySimple(map, prefix + "AlarmPolicy.", this.AlarmPolicy);
            this.SetParamArrayObj(map, prefix + "ApmServiceList.", this.ApmServiceList);
            this.SetParamSimple(map, prefix + "VerifyId", this.VerifyId);
            this.SetParamSimple(map, prefix + "PolicyDealType", this.PolicyDealType);
            this.SetParamSimple(map, prefix + "TaskPlanStartTime", this.TaskPlanStartTime);
            this.SetParamSimple(map, prefix + "TaskPlanEndTime", this.TaskPlanEndTime);
            this.SetParamArrayObj(map, prefix + "TaskOrg.", this.TaskOrg);
            this.SetParamSimple(map, prefix + "TaskIssue", this.TaskIssue);
            this.SetParamSimple(map, prefix + "TaskRegionName", this.TaskRegionName);
            this.SetParamSimple(map, prefix + "TaskArchId", this.TaskArchId);
            this.SetParamArrayObj(map, prefix + "TaskScenario.", this.TaskScenario);
            this.SetParamArrayObj(map, prefix + "TaskPurpose.", this.TaskPurpose);
        }
    }
}

