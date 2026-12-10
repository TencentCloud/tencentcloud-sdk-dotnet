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

namespace TencentCloud.Wedata.V20210820.Models
{
    using System.Collections.Generic;

    public class DescribeOperateOpsTasksRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 项目id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProjectId")]
        public string ProjectId{ get; set; }

        /// <summary>
        /// 文件夹id，多个文件夹以逗号分隔
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FolderIdList")]
        public string FolderIdList{ get; set; }

        /// <summary>
        /// 工作流id，多个工作流id之间以英文字符逗号分隔
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WorkFlowIdList")]
        public string WorkFlowIdList{ get; set; }

        /// <summary>
        /// 工作流名称，多个工作流名称之间以英文字符逗号分隔
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WorkFlowNameList")]
        public string WorkFlowNameList{ get; set; }

        /// <summary>
        /// 任务名称，多个任务名称之间以英文字符逗号分隔
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskNameList")]
        public string TaskNameList{ get; set; }

        /// <summary>
        /// 任务id，多个任务id之间以英文字符逗号分隔
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskIdList")]
        public string TaskIdList{ get; set; }

        /// <summary>
        /// 页号
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PageNumber")]
        public string PageNumber{ get; set; }

        /// <summary>
        /// 分页大小
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PageSize")]
        public string PageSize{ get; set; }

        /// <summary>
        /// 排序字段，支持字段为FirstSubmitTime和FirstRunTime，标识最近提交和首次执行事件
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SortItem")]
        public string SortItem{ get; set; }

        /// <summary>
        /// 排序类型。两种取值 DESC、ASC
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SortType")]
        public string SortType{ get; set; }

        /// <summary>
        /// 责任人，多个责任人之间以英文字符逗号分隔
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InChargeList")]
        public string InChargeList{ get; set; }

        /// <summary>
        /// 任务类型Id字符串，多个任务类型id之间以英文字符逗号分隔
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskTypeIdList")]
        public string TaskTypeIdList{ get; set; }

        /// <summary>
        /// 任务状态字符串，多个任务状态之间以英文字符逗号分隔
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StatusList")]
        public string StatusList{ get; set; }

        /// <summary>
        /// 任务周期类型字符串，多个任务周期之间以英文字符逗号分隔
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskCycleUnitList")]
        public string TaskCycleUnitList{ get; set; }

        /// <summary>
        /// 任务所属产品类型
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProductNameList")]
        public string ProductNameList{ get; set; }

        /// <summary>
        /// 数据源id或（仅针对离线同步任务）来源数据源id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SourceServiceId")]
        public string SourceServiceId{ get; set; }

        /// <summary>
        /// 数据源类型或（仅针对离线同步任务）来源数据源类型
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SourceServiceType")]
        public string SourceServiceType{ get; set; }

        /// <summary>
        /// （仅针对离线同步任务）目标数据源id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TargetServiceId")]
        public string TargetServiceId{ get; set; }

        /// <summary>
        /// （仅针对离线同步任务）目标数据源类型
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TargetServiceType")]
        public string TargetServiceType{ get; set; }

        /// <summary>
        /// 告警类型，多个类型以逗号分隔
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AlarmType")]
        public string AlarmType{ get; set; }

        /// <summary>
        /// 资源组id,多个资源组id之间以英文字符逗号分隔
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExecutorGroupIdList")]
        public string ExecutorGroupIdList{ get; set; }

        /// <summary>
        /// 任务标签
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskTags")]
        public TaskTag[] TaskTags{ get; set; }

        /// <summary>
        /// 查询关键字
        /// </summary>
        [Newtonsoft.Json.JsonProperty("KeyWord")]
        public string KeyWord{ get; set; }

        /// <summary>
        /// 实例生成方式
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InitStrategy")]
        public string InitStrategy{ get; set; }

        /// <summary>
        /// 额外请求的资源类型
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RequestResourceTypes")]
        public string[] RequestResourceTypes{ get; set; }

        /// <summary>
        /// 项目ID列表
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProjectIds")]
        public string[] ProjectIds{ get; set; }

        /// <summary>
        /// 黑名单任务ID列表，传了该值在筛选的时候会将列表中的任务ID剔除
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BlackTaskIdList")]
        public string[] BlackTaskIdList{ get; set; }

        /// <summary>
        /// 时区
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ScheduleTimeZone")]
        public string ScheduleTimeZone{ get; set; }

        /// <summary>
        /// 根据任务优先级筛选
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RunPriorityList")]
        public long?[] RunPriorityList{ get; set; }

        /// <summary>
        /// 是否包含手动工作流
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IncludeManualTask")]
        public string IncludeManualTask{ get; set; }

        /// <summary>
        /// 是否检查权限
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CheckPrivilege")]
        public bool? CheckPrivilege{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ProjectId", this.ProjectId);
            this.SetParamSimple(map, prefix + "FolderIdList", this.FolderIdList);
            this.SetParamSimple(map, prefix + "WorkFlowIdList", this.WorkFlowIdList);
            this.SetParamSimple(map, prefix + "WorkFlowNameList", this.WorkFlowNameList);
            this.SetParamSimple(map, prefix + "TaskNameList", this.TaskNameList);
            this.SetParamSimple(map, prefix + "TaskIdList", this.TaskIdList);
            this.SetParamSimple(map, prefix + "PageNumber", this.PageNumber);
            this.SetParamSimple(map, prefix + "PageSize", this.PageSize);
            this.SetParamSimple(map, prefix + "SortItem", this.SortItem);
            this.SetParamSimple(map, prefix + "SortType", this.SortType);
            this.SetParamSimple(map, prefix + "InChargeList", this.InChargeList);
            this.SetParamSimple(map, prefix + "TaskTypeIdList", this.TaskTypeIdList);
            this.SetParamSimple(map, prefix + "StatusList", this.StatusList);
            this.SetParamSimple(map, prefix + "TaskCycleUnitList", this.TaskCycleUnitList);
            this.SetParamSimple(map, prefix + "ProductNameList", this.ProductNameList);
            this.SetParamSimple(map, prefix + "SourceServiceId", this.SourceServiceId);
            this.SetParamSimple(map, prefix + "SourceServiceType", this.SourceServiceType);
            this.SetParamSimple(map, prefix + "TargetServiceId", this.TargetServiceId);
            this.SetParamSimple(map, prefix + "TargetServiceType", this.TargetServiceType);
            this.SetParamSimple(map, prefix + "AlarmType", this.AlarmType);
            this.SetParamSimple(map, prefix + "ExecutorGroupIdList", this.ExecutorGroupIdList);
            this.SetParamArrayObj(map, prefix + "TaskTags.", this.TaskTags);
            this.SetParamSimple(map, prefix + "KeyWord", this.KeyWord);
            this.SetParamSimple(map, prefix + "InitStrategy", this.InitStrategy);
            this.SetParamArraySimple(map, prefix + "RequestResourceTypes.", this.RequestResourceTypes);
            this.SetParamArraySimple(map, prefix + "ProjectIds.", this.ProjectIds);
            this.SetParamArraySimple(map, prefix + "BlackTaskIdList.", this.BlackTaskIdList);
            this.SetParamSimple(map, prefix + "ScheduleTimeZone", this.ScheduleTimeZone);
            this.SetParamArraySimple(map, prefix + "RunPriorityList.", this.RunPriorityList);
            this.SetParamSimple(map, prefix + "IncludeManualTask", this.IncludeManualTask);
            this.SetParamSimple(map, prefix + "CheckPrivilege", this.CheckPrivilege);
        }
    }
}

