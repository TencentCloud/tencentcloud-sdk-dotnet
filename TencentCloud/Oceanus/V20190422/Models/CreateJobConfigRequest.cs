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

    public class CreateJobConfigRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>作业Id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("JobId")]
        public string JobId{ get; set; }

        /// <summary>
        /// <p>主类</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EntrypointClass")]
        public string EntrypointClass{ get; set; }

        /// <summary>
        /// <p>主类入参，需要区分下Sql作业配置，Jar作业配置，Python作业配置，具体参考下面的示例值</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProgramArgs")]
        public string ProgramArgs{ get; set; }

        /// <summary>
        /// <p>备注</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Remark")]
        public string Remark{ get; set; }

        /// <summary>
        /// <p>资源引用数组</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceRefs")]
        public ResourceRef[] ResourceRefs{ get; set; }

        /// <summary>
        /// <p>作业默认并行度</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DefaultParallelism")]
        public ulong? DefaultParallelism{ get; set; }

        /// <summary>
        /// <p>系统参数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Properties")]
        public Property[] Properties{ get; set; }

        /// <summary>
        /// <p>1: 作业配置达到上限之后，自动删除可删除的最早版本</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AutoDelete")]
        public long? AutoDelete{ get; set; }

        /// <summary>
        /// <p>作业使用的 COS 存储桶名</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("COSBucket")]
        public string COSBucket{ get; set; }

        /// <summary>
        /// <p>是否采集作业日志</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LogCollect")]
        public bool? LogCollect{ get; set; }

        /// <summary>
        /// <p>JobManager规格</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("JobManagerSpec")]
        public float? JobManagerSpec{ get; set; }

        /// <summary>
        /// <p>TaskManager规格</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskManagerSpec")]
        public float? TaskManagerSpec{ get; set; }

        /// <summary>
        /// <p>CLS日志集ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClsLogsetId")]
        public string ClsLogsetId{ get; set; }

        /// <summary>
        /// <p>CLS日志主题ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClsTopicId")]
        public string ClsTopicId{ get; set; }

        /// <summary>
        /// <p>日志采集类型 2：CLS；3：COS</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LogCollectType")]
        public long? LogCollectType{ get; set; }

        /// <summary>
        /// <p>pyflink作业运行时使用的python版本</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PythonVersion")]
        public string PythonVersion{ get; set; }

        /// <summary>
        /// <p>工作空间 SerialId</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WorkSpaceId")]
        public string WorkSpaceId{ get; set; }

        /// <summary>
        /// <p>日志级别</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LogLevel")]
        public string LogLevel{ get; set; }

        /// <summary>
        /// <p>Oceanus 平台恢复作业开关 1:开启 -1: 关闭</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AutoRecover")]
        public long? AutoRecover{ get; set; }

        /// <summary>
        /// <p>类日志级别</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClazzLevels")]
        public ClazzLevel[] ClazzLevels{ get; set; }

        /// <summary>
        /// <p>是否打开专家模式</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExpertModeOn")]
        public bool? ExpertModeOn{ get; set; }

        /// <summary>
        /// <p>专家模式的配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExpertModeConfiguration")]
        public ExpertModeConfiguration ExpertModeConfiguration{ get; set; }

        /// <summary>
        /// <p>trace链路</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TraceModeOn")]
        public bool? TraceModeOn{ get; set; }

        /// <summary>
        /// <p>trace链路配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TraceModeConfiguration")]
        public TraceModeConfiguration TraceModeConfiguration{ get; set; }

        /// <summary>
        /// <p>checkpoint保留个数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CheckpointRetainedNum")]
        public long? CheckpointRetainedNum{ get; set; }

        /// <summary>
        /// <p>算子拓扑图</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("JobGraph")]
        public JobGraph JobGraph{ get; set; }

        /// <summary>
        /// <p>es索引名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EsServerlessIndex")]
        public string EsServerlessIndex{ get; set; }

        /// <summary>
        /// <p>es索引空间</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EsServerlessSpace")]
        public string EsServerlessSpace{ get; set; }

        /// <summary>
        /// <p>flink版本</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FlinkVersion")]
        public string FlinkVersion{ get; set; }

        /// <summary>
        /// <p>JobManager cpu</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("JobManagerCpu")]
        public float? JobManagerCpu{ get; set; }

        /// <summary>
        /// <p>JobManager 内存</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("JobManagerMem")]
        public float? JobManagerMem{ get; set; }

        /// <summary>
        /// <p>jdk版本</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("JdkVersion")]
        public string JdkVersion{ get; set; }

        /// <summary>
        /// <p>TaskManager cpu</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskManagerCpu")]
        public float? TaskManagerCpu{ get; set; }

        /// <summary>
        /// <p>TaskManager 内存</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskManagerMem")]
        public float? TaskManagerMem{ get; set; }

        /// <summary>
        /// <p>0=默认使用老的 1=使用新的</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UseOldSystemConnector")]
        public long? UseOldSystemConnector{ get; set; }

        /// <summary>
        /// <p>压缩参数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProgramArgsAfterGzip")]
        public string ProgramArgsAfterGzip{ get; set; }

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
        /// <p>变量替换模式</p><p>枚举值：</p><ul><li>0： 表变量替换</li><li>1： SQL全局变量替换</li></ul><p>默认值：1</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VariableReplaceMode")]
        public long? VariableReplaceMode{ get; set; }

        /// <summary>
        /// <p>user</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OperatorName")]
        public string OperatorName{ get; set; }

        /// <summary>
        /// <p>配置更新范围 0=全量(默认) 1=仅开发 2=仅运维</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ConfigScope")]
        public long? ConfigScope{ get; set; }

        /// <summary>
        /// <p>状态桶名字</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StateCOSBucket")]
        public string StateCOSBucket{ get; set; }

        /// <summary>
        /// <p>Session集群SerialId</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SessionClusterSerialId")]
        public string SessionClusterSerialId{ get; set; }

        /// <summary>
        /// <p>增量作业调度间隔(秒)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ScheduleInterval")]
        public long? ScheduleInterval{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "JobId", this.JobId);
            this.SetParamSimple(map, prefix + "EntrypointClass", this.EntrypointClass);
            this.SetParamSimple(map, prefix + "ProgramArgs", this.ProgramArgs);
            this.SetParamSimple(map, prefix + "Remark", this.Remark);
            this.SetParamArrayObj(map, prefix + "ResourceRefs.", this.ResourceRefs);
            this.SetParamSimple(map, prefix + "DefaultParallelism", this.DefaultParallelism);
            this.SetParamArrayObj(map, prefix + "Properties.", this.Properties);
            this.SetParamSimple(map, prefix + "AutoDelete", this.AutoDelete);
            this.SetParamSimple(map, prefix + "COSBucket", this.COSBucket);
            this.SetParamSimple(map, prefix + "LogCollect", this.LogCollect);
            this.SetParamSimple(map, prefix + "JobManagerSpec", this.JobManagerSpec);
            this.SetParamSimple(map, prefix + "TaskManagerSpec", this.TaskManagerSpec);
            this.SetParamSimple(map, prefix + "ClsLogsetId", this.ClsLogsetId);
            this.SetParamSimple(map, prefix + "ClsTopicId", this.ClsTopicId);
            this.SetParamSimple(map, prefix + "LogCollectType", this.LogCollectType);
            this.SetParamSimple(map, prefix + "PythonVersion", this.PythonVersion);
            this.SetParamSimple(map, prefix + "WorkSpaceId", this.WorkSpaceId);
            this.SetParamSimple(map, prefix + "LogLevel", this.LogLevel);
            this.SetParamSimple(map, prefix + "AutoRecover", this.AutoRecover);
            this.SetParamArrayObj(map, prefix + "ClazzLevels.", this.ClazzLevels);
            this.SetParamSimple(map, prefix + "ExpertModeOn", this.ExpertModeOn);
            this.SetParamObj(map, prefix + "ExpertModeConfiguration.", this.ExpertModeConfiguration);
            this.SetParamSimple(map, prefix + "TraceModeOn", this.TraceModeOn);
            this.SetParamObj(map, prefix + "TraceModeConfiguration.", this.TraceModeConfiguration);
            this.SetParamSimple(map, prefix + "CheckpointRetainedNum", this.CheckpointRetainedNum);
            this.SetParamObj(map, prefix + "JobGraph.", this.JobGraph);
            this.SetParamSimple(map, prefix + "EsServerlessIndex", this.EsServerlessIndex);
            this.SetParamSimple(map, prefix + "EsServerlessSpace", this.EsServerlessSpace);
            this.SetParamSimple(map, prefix + "FlinkVersion", this.FlinkVersion);
            this.SetParamSimple(map, prefix + "JobManagerCpu", this.JobManagerCpu);
            this.SetParamSimple(map, prefix + "JobManagerMem", this.JobManagerMem);
            this.SetParamSimple(map, prefix + "JdkVersion", this.JdkVersion);
            this.SetParamSimple(map, prefix + "TaskManagerCpu", this.TaskManagerCpu);
            this.SetParamSimple(map, prefix + "TaskManagerMem", this.TaskManagerMem);
            this.SetParamSimple(map, prefix + "UseOldSystemConnector", this.UseOldSystemConnector);
            this.SetParamSimple(map, prefix + "ProgramArgsAfterGzip", this.ProgramArgsAfterGzip);
            this.SetParamSimple(map, prefix + "CheckpointTimeoutSecond", this.CheckpointTimeoutSecond);
            this.SetParamSimple(map, prefix + "CheckpointIntervalSecond", this.CheckpointIntervalSecond);
            this.SetParamSimple(map, prefix + "VariableReplaceMode", this.VariableReplaceMode);
            this.SetParamSimple(map, prefix + "OperatorName", this.OperatorName);
            this.SetParamSimple(map, prefix + "ConfigScope", this.ConfigScope);
            this.SetParamSimple(map, prefix + "StateCOSBucket", this.StateCOSBucket);
            this.SetParamSimple(map, prefix + "SessionClusterSerialId", this.SessionClusterSerialId);
            this.SetParamSimple(map, prefix + "ScheduleInterval", this.ScheduleInterval);
        }
    }
}

