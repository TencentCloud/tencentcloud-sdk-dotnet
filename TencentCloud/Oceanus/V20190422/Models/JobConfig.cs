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

    public class JobConfig : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>作业Id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("JobId")]
        public string JobId{ get; set; }

        /// <summary>
        /// <p>主类</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EntrypointClass")]
        public string EntrypointClass{ get; set; }

        /// <summary>
        /// <p>主类入参</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProgramArgs")]
        public string ProgramArgs{ get; set; }

        /// <summary>
        /// <p>备注</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Remark")]
        public string Remark{ get; set; }

        /// <summary>
        /// <p>作业配置创建时间</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateTime")]
        public string CreateTime{ get; set; }

        /// <summary>
        /// <p>作业配置的版本号</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Version")]
        public long? Version{ get; set; }

        /// <summary>
        /// <p>作业默认并行度</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DefaultParallelism")]
        public ulong? DefaultParallelism{ get; set; }

        /// <summary>
        /// <p>系统参数</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Properties")]
        public Property[] Properties{ get; set; }

        /// <summary>
        /// <p>引用资源</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceRefDetails")]
        public ResourceRefDetail[] ResourceRefDetails{ get; set; }

        /// <summary>
        /// <p>创建者uin</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreatorUin")]
        public string CreatorUin{ get; set; }

        /// <summary>
        /// <p>作业配置上次启动时间</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpdateTime")]
        public string UpdateTime{ get; set; }

        /// <summary>
        /// <p>作业绑定的存储桶</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("COSBucket")]
        public string COSBucket{ get; set; }

        /// <summary>
        /// <p>是否启用日志收集，0-未启用，1-采集到cls，4-采集到cos，5-采集到es</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LogCollect")]
        public long? LogCollect{ get; set; }

        /// <summary>
        /// <p>作业的最大并行度</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MaxParallelism")]
        public ulong? MaxParallelism{ get; set; }

        /// <summary>
        /// <p>JobManager规格</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("JobManagerSpec")]
        public float? JobManagerSpec{ get; set; }

        /// <summary>
        /// <p>TaskManager规格</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskManagerSpec")]
        public float? TaskManagerSpec{ get; set; }

        /// <summary>
        /// <p>CLS日志集ID</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClsLogsetId")]
        public string ClsLogsetId{ get; set; }

        /// <summary>
        /// <p>CLS日志主题ID</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClsTopicId")]
        public string ClsTopicId{ get; set; }

        /// <summary>
        /// <p>pyflink作业运行的python版本</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PythonVersion")]
        public string PythonVersion{ get; set; }

        /// <summary>
        /// <p>Oceanus 平台恢复作业开关 1:开启 -1: 关闭</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AutoRecover")]
        public long? AutoRecover{ get; set; }

        /// <summary>
        /// <p>日志级别</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LogLevel")]
        public string LogLevel{ get; set; }

        /// <summary>
        /// <p>类日志级别</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClazzLevels")]
        public ClazzLevel[] ClazzLevels{ get; set; }

        /// <summary>
        /// <p>是否开启专家模式</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExpertModeOn")]
        public bool? ExpertModeOn{ get; set; }

        /// <summary>
        /// <p>专家模式的配置</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExpertModeConfiguration")]
        public ExpertModeConfiguration ExpertModeConfiguration{ get; set; }

        /// <summary>
        /// <p>trace链路</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TraceModeOn")]
        public bool? TraceModeOn{ get; set; }

        /// <summary>
        /// <p>trace链路配置</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TraceModeConfiguration")]
        public TraceModeConfiguration TraceModeConfiguration{ get; set; }

        /// <summary>
        /// <p>checkpoint保留个数</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CheckpointRetainedNum")]
        public long? CheckpointRetainedNum{ get; set; }

        /// <summary>
        /// <p>算子拓扑图</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("JobGraph")]
        public JobGraph JobGraph{ get; set; }

        /// <summary>
        /// <p>es索引</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EsServerlessIndex")]
        public string EsServerlessIndex{ get; set; }

        /// <summary>
        /// <p>es空间</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EsServerlessSpace")]
        public string EsServerlessSpace{ get; set; }

        /// <summary>
        /// <p>es索引中文</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IndexName")]
        public string IndexName{ get; set; }

        /// <summary>
        /// <p>es空间中文</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WorkspaceName")]
        public string WorkspaceName{ get; set; }

        /// <summary>
        /// <p>flink 版本</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FlinkVersion")]
        public string FlinkVersion{ get; set; }

        /// <summary>
        /// <p>jdk版本</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("JdkVersion")]
        public string JdkVersion{ get; set; }

        /// <summary>
        /// <p>jm使用cpu数目</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("JobManagerCpu")]
        public float? JobManagerCpu{ get; set; }

        /// <summary>
        /// <p>jm使用内存数目</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("JobManagerMem")]
        public float? JobManagerMem{ get; set; }

        /// <summary>
        /// <p>tm使用cpu数</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskManagerCpu")]
        public float? TaskManagerCpu{ get; set; }

        /// <summary>
        /// <p>tm使用mem数</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskManagerMem")]
        public float? TaskManagerMem{ get; set; }

        /// <summary>
        /// <p>运行中配置</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("JobConfigItem")]
        public JobConfig JobConfigItem{ get; set; }

        /// <summary>
        /// <p>checkpoint 超时时间</p><p>单位：秒</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CheckpointTimeoutSecond")]
        public long? CheckpointTimeoutSecond{ get; set; }

        /// <summary>
        /// <p>checkpoint 间隔时间</p><p>单位：秒</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CheckpointIntervalSecond")]
        public long? CheckpointIntervalSecond{ get; set; }

        /// <summary>
        /// <p>变量替换模式</p><p>枚举值：</p><ul><li>0： 表变量替换</li><li>1： 全局SQL变量替换</li></ul><p>默认值：0</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VariableReplaceMode")]
        public long? VariableReplaceMode{ get; set; }

        /// <summary>
        /// <p>快照桶</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StateCOSBucket")]
        public string StateCOSBucket{ get; set; }

        /// <summary>
        /// <p>日志桶</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LogCOSBucket")]
        public string LogCOSBucket{ get; set; }

        /// <summary>
        /// <p>是否支持滚动删除，0，手动删除，1，自动滚动删除</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsLocked")]
        public long? IsLocked{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "JobId", this.JobId);
            this.SetParamSimple(map, prefix + "EntrypointClass", this.EntrypointClass);
            this.SetParamSimple(map, prefix + "ProgramArgs", this.ProgramArgs);
            this.SetParamSimple(map, prefix + "Remark", this.Remark);
            this.SetParamSimple(map, prefix + "CreateTime", this.CreateTime);
            this.SetParamSimple(map, prefix + "Version", this.Version);
            this.SetParamSimple(map, prefix + "DefaultParallelism", this.DefaultParallelism);
            this.SetParamArrayObj(map, prefix + "Properties.", this.Properties);
            this.SetParamArrayObj(map, prefix + "ResourceRefDetails.", this.ResourceRefDetails);
            this.SetParamSimple(map, prefix + "CreatorUin", this.CreatorUin);
            this.SetParamSimple(map, prefix + "UpdateTime", this.UpdateTime);
            this.SetParamSimple(map, prefix + "COSBucket", this.COSBucket);
            this.SetParamSimple(map, prefix + "LogCollect", this.LogCollect);
            this.SetParamSimple(map, prefix + "MaxParallelism", this.MaxParallelism);
            this.SetParamSimple(map, prefix + "JobManagerSpec", this.JobManagerSpec);
            this.SetParamSimple(map, prefix + "TaskManagerSpec", this.TaskManagerSpec);
            this.SetParamSimple(map, prefix + "ClsLogsetId", this.ClsLogsetId);
            this.SetParamSimple(map, prefix + "ClsTopicId", this.ClsTopicId);
            this.SetParamSimple(map, prefix + "PythonVersion", this.PythonVersion);
            this.SetParamSimple(map, prefix + "AutoRecover", this.AutoRecover);
            this.SetParamSimple(map, prefix + "LogLevel", this.LogLevel);
            this.SetParamArrayObj(map, prefix + "ClazzLevels.", this.ClazzLevels);
            this.SetParamSimple(map, prefix + "ExpertModeOn", this.ExpertModeOn);
            this.SetParamObj(map, prefix + "ExpertModeConfiguration.", this.ExpertModeConfiguration);
            this.SetParamSimple(map, prefix + "TraceModeOn", this.TraceModeOn);
            this.SetParamObj(map, prefix + "TraceModeConfiguration.", this.TraceModeConfiguration);
            this.SetParamSimple(map, prefix + "CheckpointRetainedNum", this.CheckpointRetainedNum);
            this.SetParamObj(map, prefix + "JobGraph.", this.JobGraph);
            this.SetParamSimple(map, prefix + "EsServerlessIndex", this.EsServerlessIndex);
            this.SetParamSimple(map, prefix + "EsServerlessSpace", this.EsServerlessSpace);
            this.SetParamSimple(map, prefix + "IndexName", this.IndexName);
            this.SetParamSimple(map, prefix + "WorkspaceName", this.WorkspaceName);
            this.SetParamSimple(map, prefix + "FlinkVersion", this.FlinkVersion);
            this.SetParamSimple(map, prefix + "JdkVersion", this.JdkVersion);
            this.SetParamSimple(map, prefix + "JobManagerCpu", this.JobManagerCpu);
            this.SetParamSimple(map, prefix + "JobManagerMem", this.JobManagerMem);
            this.SetParamSimple(map, prefix + "TaskManagerCpu", this.TaskManagerCpu);
            this.SetParamSimple(map, prefix + "TaskManagerMem", this.TaskManagerMem);
            this.SetParamObj(map, prefix + "JobConfigItem.", this.JobConfigItem);
            this.SetParamSimple(map, prefix + "CheckpointTimeoutSecond", this.CheckpointTimeoutSecond);
            this.SetParamSimple(map, prefix + "CheckpointIntervalSecond", this.CheckpointIntervalSecond);
            this.SetParamSimple(map, prefix + "VariableReplaceMode", this.VariableReplaceMode);
            this.SetParamSimple(map, prefix + "StateCOSBucket", this.StateCOSBucket);
            this.SetParamSimple(map, prefix + "LogCOSBucket", this.LogCOSBucket);
            this.SetParamSimple(map, prefix + "IsLocked", this.IsLocked);
        }
    }
}

